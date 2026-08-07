# Orbit — Project Management Tool

Orbit is a full-stack, collaborative project management application, similar to Trello/Asana. Teams can organize work into projects and workspaces, manage tasks across multiple views (Board, Timeline, Calendar, Files), assign work, comment, and collaborate in real time.

---

## ✨ Features

- **Authentication** — Register and log in with a username, email, and password (JWT-based), plus a built-in demo account for quick exploration.
- **Workspaces & Projects** — Organize projects under workspaces (e.g. *Northstar*) and create new projects at any time.
- **Task Management** — Create and edit tasks with a label (e.g. Planning, Design, Research), a due date, and a checklist counter.
- **Task Assignment** — Assign tasks to team members and update task status (To do → In progress → In review → Done) from a task detail modal.
- **Comments & Activity** — Each task has an activity log where the team can leave comments.
- **Notifications** — An inbox with unread indicators keeps the team up to date.
- **Multiple Views**
  - **Board** — Kanban-style board grouped by status.
  - **Timeline** — Gantt-style schedule showing task durations across the coming weeks.
  - **Calendar** — Monthly calendar view of deadlines and commitments.
  - **Files** — Shared project assets (PDF, Figma, XLS, PNG, etc.) with upload support.
- **Team Invites** — Invite teammates to a project by email.
- **Real-Time Collaboration** — Live updates are pushed to all connected team members instantly via Socket.IO (no page refresh needed).

---

## 🛠️ Tech Stack

**Frontend**
- HTML, CSS, JavaScript

**Backend**
- Node.js
- Express.js
- MongoDB (Mongoose)
- Socket.IO — real-time communication
- JWT — authentication
- bcryptjs — password hashing
- dotenv — environment configuration

---

## 🗄️ Database Collections

| Collection      | Purpose                                  |
|------------------|-------------------------------------------|
| `Users`          | User accounts and credentials             |
| `Projects`       | Projects and their workspaces/members     |
| `Tasks`          | Tasks, their status, assignee, and dates  |
| `Comments`       | Comments/activity attached to tasks       |
| `Notifications`  | User notifications and inbox items        |

---

## 🔒 Security

- JWT-based authentication for protected routes
- Passwords hashed with `bcryptjs`
- All sensitive API routes require a valid auth token

---

## 📡 API Summary

| Endpoint             | Description                          |
|-----------------------|---------------------------------------|
| `/api/auth`           | Register, login, and session handling |
| `/api/projects`       | Create, fetch, and manage projects    |
| `/api/tasks`          | Create, update, assign, and fetch tasks |
| `/api/comments`       | Add and fetch comments on tasks       |
| `/api/notifications`  | Fetch and manage user notifications   |
| `/api/bootstrap`      | Initial app/demo data setup           |

---

## 🚀 Getting Started

### Prerequisites
- [Node.js](https://nodejs.org/) (LTS recommended)
- [MongoDB](https://www.mongodb.com/) (local instance or a hosted URI, e.g. MongoDB Atlas)

### Installation

```bash
# Clone the repository
git clone <your-repo-url>
cd orbit

# Install dependencies
npm install
```

### Environment Variables

Create a `.env` file in the project root:

```env
PORT=3000
MONGODB_URI=mongodb://localhost:27017/orbit
JWT_SECRET=your_jwt_secret_here
```

### Run the App

```bash
npm start
```

The app will be available at [http://localhost:3000](http://localhost:3000).

### Demo Account

You can skip creating an account and log in instantly using the demo credentials shown on the login screen.

---

## 📋 Usage

1. **Sign up / Log in** from the welcome screen.
2. **Create or select a workspace**, then create a new project.
3. **Add tasks** to the board, assign them to teammates, and set due dates.
4. **Switch views** — Board, Timeline, Calendar, or Files — to track progress from different angles.
5. **Invite teammates** by email from the Files tab (or project settings).
6. **Collaborate in real time** — changes made by teammates appear instantly, confirmed by the "Live collaboration active" notification.

---

## 📄 License

This project is provided for educational/demo purposes. Add your preferred license here.
