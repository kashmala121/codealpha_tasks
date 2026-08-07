require('dotenv').config();
const express = require('express');
const http = require('http');
const { Server } = require('socket.io');
const mongoose = require('mongoose');
const bcrypt = require('bcryptjs');
const jwt = require('jsonwebtoken');
const path = require('path');
const app = express();
const server = http.createServer(app);
const io = new Server(server);

const PORT = process.env.PORT || 3000;
const MONGODB_URI = process.env.MONGODB_URI || 'mongodb://127.0.0.1:27017/orbit_pm';
const JWT_SECRET = process.env.JWT_SECRET || 'change-this-secret-before-deploying';
app.use(express.json());
app.use(express.static(path.join(__dirname, 'public')));

const userSchema = new mongoose.Schema({ name:String, email:{type:String,unique:true}, password:String, initials:String, role:{type:String,default:'Member'} }, {timestamps:true});
const projectSchema = new mongoose.Schema({ name:String, emoji:{type:String,default:'◆'}, color:{type:String,default:'#6757d8'}, due:String, owner:{type:mongoose.Schema.Types.ObjectId,ref:'User'}, members:[{type:mongoose.Schema.Types.ObjectId,ref:'User'}] }, {timestamps:true});
const taskSchema = new mongoose.Schema({ project:{type:mongoose.Schema.Types.ObjectId,ref:'Project'}, column:{type:String,default:'todo'}, title:String, tag:{type:String,default:'Planning'}, tagColor:{type:String,default:'blue'}, assignee:{type:mongoose.Schema.Types.ObjectId,ref:'User'}, due:{type:String,default:'No due date'}, description:String }, {timestamps:true});
const commentSchema = new mongoose.Schema({ task:{type:mongoose.Schema.Types.ObjectId,ref:'Task'}, author:{type:mongoose.Schema.Types.ObjectId,ref:'User'}, text:String }, {timestamps:true});
const notificationSchema = new mongoose.Schema({ user:{type:mongoose.Schema.Types.ObjectId,ref:'User'}, text:String, read:{type:Boolean,default:false} }, {timestamps:true});
const User=mongoose.model('User',userSchema), Project=mongoose.model('Project',projectSchema), Task=mongoose.model('Task',taskSchema), Comment=mongoose.model('Comment',commentSchema), Notification=mongoose.model('Notification',notificationSchema);
const columns=[{id:'todo',name:'To do',color:'#8b92a6'},{id:'progress',name:'In progress',color:'#6b58eb'},{id:'review',name:'In review',color:'#e99b43'},{id:'done',name:'Done',color:'#35b88b'}];
function publish(event,payload={}){io.emit('board:update',{event,payload,at:Date.now()});}
const tokenFor=user=>jwt.sign({id:user._id},JWT_SECRET,{expiresIn:'7d'});
async function auth(req,res,next){try{const token=(req.headers.authorization||'').replace('Bearer ','');req.user=await User.findById(jwt.verify(token,JWT_SECRET).id);if(!req.user)throw Error();next();}catch{return res.status(401).json({error:'Please log in first'});}}
function initials(name){return name.split(' ').map(x=>x[0]).join('').slice(0,2).toUpperCase()}
function safeUser(user){return {id:user._id,name:user.name,email:user.email,initials:user.initials,role:user.role}}

app.post('/api/auth/register',async(req,res)=>{try{const {name,email,password}=req.body;if(!name||!email||!password)return res.status(400).json({error:'Name, email and password are required'});const user=await User.create({name,email:email.toLowerCase(),password:await bcrypt.hash(password,12),initials:initials(name)});res.status(201).json({token:tokenFor(user),user:safeUser(user)});}catch(e){res.status(409).json({error:'This email is already registered'});}});
app.post('/api/auth/login',async(req,res)=>{const user=await User.findOne({email:(req.body.email||'').toLowerCase()});if(!user||!await bcrypt.compare(req.body.password||'',user.password))return res.status(401).json({error:'Invalid email or password'});res.json({token:tokenFor(user),user:safeUser(user)});});
io.on('connection',socket=>socket.emit('board:connected',{message:'Real-time collaboration connected'}));
app.get('/api/bootstrap',auth,async(req,res)=>{const projects=await Project.find({members:req.user._id});const projectIds=projects.map(p=>p._id);const tasks=await Task.find({project:{$in:projectIds}}).populate('assignee','initials name');const comments=await Comment.find({task:{$in:tasks.map(t=>t._id)}}).populate('author','name initials');const mappedTasks=tasks.map(t=>({id:t._id,projectId:t.project,column:t.column,title:t.title,tag:t.tag,tagColor:t.tagColor,assignee:t.assignee?.initials||'--',avatar:'#705de8',due:t.due,description:t.description,comments:comments.filter(c=>String(c.task)===String(t._id)).length}));const mappedComments={};comments.forEach(c=>{(mappedComments[c.task]||=[]).push({author:c.author.name,initials:c.author.initials,time:c.createdAt.toLocaleString(),text:c.text})});res.json({user:safeUser(req.user),projects:projects.map(p=>({id:p._id,name:p.name,emoji:p.emoji,color:p.color,members:p.members.length,due:p.due})),columns,tasks:mappedTasks,comments:mappedComments});});
app.post('/api/projects',auth,async(req,res)=>{const p=await Project.create({name:req.body.name,emoji:req.body.emoji,color:req.body.color,due:req.body.due,owner:req.user._id,members:[req.user._id]});publish('project');res.status(201).json({id:p._id,name:p.name,emoji:p.emoji,color:p.color,members:1,due:p.due});});
app.post('/api/projects/:id/members',auth,async(req,res)=>{const member=await User.findOne({email:req.body.email?.toLowerCase()});if(!member)return res.status(404).json({error:'User not found'});await Project.findByIdAndUpdate(req.params.id,{$addToSet:{members:member._id}});publish('project');res.json({message:'Member added'});});
app.get('/api/users',auth,async(req,res)=>res.json((await User.find().select('name email initials role')).map(safeUser)));
app.post('/api/tasks',auth,async(req,res)=>{const assigned=await User.findById(req.body.assigneeId||req.user._id) || req.user;const t=await Task.create({project:req.body.projectId,column:req.body.column,title:req.body.title,tag:req.body.tag,tagColor:req.body.tagColor,assignee:assigned._id,due:req.body.due,description:req.body.description});await Notification.create({user:assigned._id,text:`New task assigned: ${t.title}`});publish('task',{taskId:t._id});res.status(201).json({id:t._id,projectId:t.project,column:t.column,title:t.title,tag:t.tag,tagColor:t.tagColor,assignee:assigned.initials,avatar:'#705de8',due:t.due,description:t.description,comments:0});});
app.patch('/api/tasks/:id',auth,async(req,res)=>{const {column,title,due,description,tag,tagColor,assigneeId}=req.body;const values={column,title,due,description,tag,tagColor};if(assigneeId)values.assignee=assigneeId;const t=await Task.findByIdAndUpdate(req.params.id,values,{new:true,omitUndefined:true}).populate('assignee','initials');if(!t)return res.status(404).json({error:'Task not found'});publish('task',{taskId:t._id});res.json({id:t._id,column:t.column,title:t.title,assignee:t.assignee?.initials||'--',due:t.due,description:t.description});});
app.post('/api/tasks/:id/comments',auth,async(req,res)=>{const c=await Comment.create({task:req.params.id,author:req.user._id,text:req.body.text});const t=await Task.findById(req.params.id);await Notification.create({user:req.user._id,text:`New comment on ${t.title}`});publish('comment');res.status(201).json({author:req.user.name,initials:req.user.initials,time:'Just now',text:c.text});});
app.get('/api/notifications',auth,async(req,res)=>res.json(await Notification.find({user:req.user._id}).sort({createdAt:-1}).limit(20)));
app.post('/api/notifications/read',auth,async(req,res)=>{await Notification.updateMany({user:req.user._id},{read:true});res.json({ok:true});});

async function seed(){if(await User.countDocuments())return;const user=await User.create({name:'Maya Chen',email:'maya@orbit.local',password:await bcrypt.hash('demo123',12),initials:'MC',role:'Product designer'});const project=await Project.create({name:'Website Redesign',emoji:'✦',color:'#7c5cff',due:'Jun 28',owner:user._id,members:[user._id]});await Task.insertMany([{project:project._id,title:'Competitor research',column:'todo',tag:'Research',tagColor:'purple',assignee:user._id,due:'Today',description:'Review leading competitor experiences and capture useful patterns.'},{project:project._id,title:'Design system audit',column:'progress',tag:'Design',tagColor:'pink',assignee:user._id,due:'Tomorrow',description:'Audit components for consistency and accessibility.'}]);console.log('Demo login: maya@orbit.local / demo123');}
mongoose.connect(MONGODB_URI).then(async()=>{console.log('MongoDB connected');await seed();server.listen(PORT,()=>console.log(`Orbit running at http://localhost:${PORT}`));}).catch(err=>{console.error('MongoDB connection failed:',err.message);process.exit(1);});
