# ConnectSphere — Full Stack Social Media Platform

A complete social media web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core (Code First)**, **SQL Server LocalDB**, and **Bootstrap 5** — now with a modern Instagram/Facebook-style redesign and bonus features (Saved Posts, Notifications, Suggested Users, Dark Mode, Hashtags, Image Viewer, Infinite Scroll).

> **Architecture note:** This project intentionally uses **MVC only** (no Web API controllers) and calls **Entity Framework Core directly from controllers** — no repository/service pattern — per the project requirements. All original functionality (auth, profiles, posts, comments, likes, follows, search, dashboard) is unchanged; everything below is additive.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core MVC (.NET 8) |
| ORM | Entity Framework Core 8 (Code First + Migrations) |
| Database | SQL Server LocalDB |
| Auth | ASP.NET Core Identity (cookie-based) |
| Frontend | Razor Views, Bootstrap 5, Bootstrap Icons, Google Fonts (Inter/Poppins), vanilla JavaScript |

---

## Core Features (unchanged)

- **Auth:** Register, Login, Logout, hashed passwords via Identity, cookie authentication, `[Authorize]` protected actions
- **Profiles:** Bio, location, profile picture upload, cover banner, date joined, followers/following/post counts, edit profile
- **Posts:** Create/Edit/Delete own posts (with confirmation dialog), optional image upload, global feed (newest first), per-user post list
- **Comments:** Add/Edit/Delete own comments, displayed under each post
- **Likes:** Like/Unlike toggle, duplicate likes prevented by a **unique DB index** on `(PostId, UserId)`
- **Follow system:** Follow/Unfollow toggle, self-follow blocked by a **DB CHECK constraint**, duplicate follows prevented by a **unique index** on `(FollowerId, FollowingId)`, Followers/Following list pages
- **Search:** Search users (name/username) and posts (content) with tabbed results
- **Dashboard:** Total users, posts, comments, likes, follows + recent activity, with hover-lift stat cards

## New in this update

- **Saved Posts (Bookmarks):** Bookmark icon on every post, `/SavedPost` page listing everything you've saved, unique index prevents duplicate saves
- **Notifications:** Bell icon with unread badge + dropdown, full `/Notification` page; alerts fire for new follows, likes, comments, and new posts from people you follow
- **Suggested Users:** Sidebar widget on the home feed recommending users you don't already follow (ranked by post count)
- **Trending Hashtags:** `#hashtags` inside post content become clickable links; a sidebar widget surfaces the most-used tags across recent posts; `/Hashtag/Index?tag=xyz` shows all posts using a tag
- **Dark Mode:** Toggle in the navbar, preference saved in `localStorage`, full dark theme via CSS variables
- **Share Posts:** Share button copies a direct post link to the clipboard (or opens the native share sheet on supported devices)
- **Image Viewer:** Clicking a post image opens a fullscreen lightbox with click-to-zoom
- **Infinite Scroll:** The home feed loads the first 8 posts, then fetches more automatically as you scroll (`IntersectionObserver` + a `LoadMore` action)
- **Loading Skeletons:** Shimmer placeholders shown while more posts are being fetched
- **Improved Empty States:** Friendly icon + message + call-to-action for no posts / no notifications / no followers / no following / no search results
- **Redesigned UI:** Slimmer navbar, pill-shaped search bar, Inter/Poppins fonts, `#6366F1 → #3B82F6` gradient, 18px-radius cards with soft shadows and hover-lift, rounded buttons with hover animation, larger avatars, full responsive footer (logo, quick links, about, contact, social icons)

---

## Project Structure

```
SocialMediaApp/
├── Controllers/
│   ├── HomeController.cs          # Feed + infinite scroll (LoadMore)
│   ├── AccountController.cs       # Register / Login / Logout
│   ├── ProfileController.cs       # View/Edit profile, Followers/Following
│   ├── PostController.cs          # Post CRUD
│   ├── CommentController.cs       # Comment CRUD
│   ├── LikeController.cs          # Like/Unlike toggle (+ notification)
│   ├── FollowController.cs        # Follow/Unfollow toggle (+ notification)
│   ├── SavedPostController.cs     # Bookmark toggle + Saved Posts page
│   ├── NotificationController.cs  # Notifications list + mark-as-read
│   ├── HashtagController.cs       # Posts filtered by hashtag
│   ├── SearchController.cs        # User + post search
│   └── DashboardController.cs     # Platform statistics
├── ViewComponents/
│   ├── NotificationBellViewComponent.cs   # Navbar bell dropdown
│   ├── SuggestedUsersViewComponent.cs     # Home sidebar widget
│   └── TrendingHashtagsViewComponent.cs   # Home sidebar widget
├── Helpers/
│   └── PostViewModelMapper.cs     # Shared Post -> PostViewModel projection + hashtag extraction
├── Data/
│   └── ApplicationDbContext.cs    # EF Core Identity DbContext + Fluent API config
├── Models/
│   ├── ApplicationUser.cs, UserProfile.cs, Post.cs, Comment.cs, Like.cs, Follow.cs
│   ├── Notification.cs, SavedPost.cs
│   └── ViewModels/
├── Views/
│   ├── Shared/                    # _Layout, _PostCard, _UserListItem, Components/*
│   ├── Home/, Account/, Profile/, Post/, Search/, Dashboard/
│   └── Notification/, SavedPost/, Hashtag/
├── wwwroot/
│   ├── css/site.css               # Includes dark mode, skeletons, hashtags, image modal, footer
│   ├── js/site.js                 # Dark mode, image viewer, share, infinite scroll
│   └── images/{profiles,posts}/   # Uploaded images land here
├── Program.cs
├── appsettings.json
└── SocialMediaApp.csproj
```

---

## Database Schema

| Table | Notes |
|---|---|
| `AspNetUsers` | Identity users (extended with `FullName`) |
| `UserProfiles` | 1-to-1 with `AspNetUsers`; Bio, Location, ProfilePicturePath, DateJoined |
| `Posts` | Many-to-1 with `AspNetUsers` |
| `Comments` | Many-to-1 with `Posts` and `AspNetUsers` |
| `Likes` | Many-to-1 with `Posts` and `AspNetUsers`; **unique index** `(PostId, UserId)` |
| `Follows` | Self-referencing via `AspNetUsers` (`FollowerId`, `FollowingId`); **unique index** `(FollowerId, FollowingId)`; **CHECK** `FollowerId <> FollowingId` |
| `Notifications` | `RecipientId` / `ActorId` reference `AspNetUsers`; optional `PostId`; `Type` (Follow, Like, Comment, NewPost), `IsRead`, `CreatedAt` |
| `SavedPosts` | `UserId` + `PostId`; **unique index** `(UserId, PostId)` prevents duplicate bookmarks |

> **Cascade-delete note:** `Notifications.PostId` and `SavedPosts.PostId` use `Restrict` (not `Cascade`), because SQL Server disallows multiple cascade paths to the same table (both are already reachable via a cascade from `AspNetUsers`). `PostController.Delete` therefore removes related `SavedPosts`/`Notifications` rows explicitly before deleting a post — this is already handled in code, no action needed on your part.

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB (installed with Visual Studio, or via the [SQL Server Express/LocalDB installer](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb))
- Visual Studio 2022 (17.8+) or VS Code / `dotnet` CLI

> This code was generated in an environment without the .NET SDK available, so the NuGet packages have **not** been restored and the EF Core migration has **not** been generated/run yet. Follow the steps below on your local machine. If you already had an `InitialCreate` migration from a previous version of this project, you'll need a **new migration** — this update adds the `Notifications` and `SavedPosts` tables.

### 1. Restore packages

```bash
cd SocialMediaApp
dotnet restore
```

### 2. Create (or update) the database migration

```bash
dotnet tool install --global dotnet-ef   # if you don't already have it

# First time setting up the project:
dotnet ef migrations add InitialCreate
dotnet ef database update

# If you already had a database from before this update:
dotnet ef migrations add AddNotificationsAndSavedPosts
dotnet ef database update
```

### 3. Run the app

```bash
dotnet run
```

Then browse to `https://localhost:7285` (or the URL shown in the console).

### 4. (Optional) Change the connection string

Edit `appsettings.json` if you want to point at a different SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SocialMediaAppDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```

---

## Key Design Decisions

- **No Web API / no Repository Pattern:** every controller injects `ApplicationDbContext` and `UserManager<ApplicationUser>` directly and queries EF Core in the action methods. `Helpers/PostViewModelMapper.cs` is a plain static mapper (not a repository) that just centralizes the repeated "Post entity → PostViewModel" projection so it isn't copy-pasted seven times.
- **Duplicate-prevention at the database level:** Like, Follow, and SavedPost all have unique composite indexes, and Follow additionally has a CHECK constraint blocking self-follows — so the rules hold even under concurrent requests.
- **File uploads:** profile pictures and post images are saved to `wwwroot/images/profiles` and `wwwroot/images/posts` with GUID filenames, and only image extensions (`.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`) are accepted, with size limits enforced server-side.
- **Authorization:** `[Authorize]` is applied at the controller level for `Post`, `Comment`, `Like`, `Follow`, `SavedPost`, `Notification`, and `Dashboard`; ownership checks (`post.UserId == currentUserId`) guard Edit/Delete actions and return `403 Forbidden` otherwise.
- **Infinite scroll without a SPA framework:** `HomeController.LoadMore` returns a Razor **partial view** (`_PostsPartial`), which the browser fetches with `fetch()` and appends to the DOM — no client-side framework needed, and it degrades gracefully (the first page always renders server-side).
- **Dark mode without a build step:** implemented purely with a `data-theme="dark"` attribute on `<html>` and CSS variable overrides, toggled by vanilla JS and persisted in `localStorage`.

## Test Drive Checklist

1. Register two accounts (e.g. `alice` and `bob`).
2. Log in as `alice`, edit her profile (bio, location, picture), then create a post with an image and a `#travel` hashtag in the caption.
3. Log out, log in as `bob` — you should see `alice` in the **Suggested Users** sidebar. Follow her, like her post, and leave a comment.
4. As `alice`, check the **bell icon** — you should see notifications for the follow, like, and comment.
5. Click the `#travel` hashtag on the post to confirm it opens the hashtag search page; check the **Trending Hashtags** widget on the home feed.
6. Bookmark a post (bookmark icon) and confirm it shows up under **Saved Posts**.
7. Click a post image to confirm the fullscreen viewer opens (click again to zoom).
8. Toggle **dark mode**, refresh the page, and confirm the preference persisted.
9. Scroll to the bottom of the home feed to confirm more posts load automatically (create 9+ posts total to see it trigger).
10. Try liking the same post twice from the same account — it should toggle to "unlike" instead of duplicating.
11. Try visiting `/Follow/Toggle` with your own user ID as the target — it's blocked both by the controller and the DB CHECK constraint.
