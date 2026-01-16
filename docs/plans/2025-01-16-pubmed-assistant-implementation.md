# PubMed Research Assistant - Implementation Plan

> **For Claude:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Build an AI-powered web app that helps researchers search PubMed with natural language, manage literature collections, and generate AI summaries.

**Architecture:** Next.js 14 full-stack app with App Router, Prisma ORM with SQLite for local development, NextAuth.js for authentication, and Vercel AI SDK for multi-LLM support. The app connects to NCBI E-utilities API for PubMed searches.

**Tech Stack:** Next.js 14, TypeScript, Tailwind CSS, shadcn/ui, Prisma, SQLite, NextAuth.js v5, Vercel AI SDK, Recharts

---

## Phase 1: Project Setup

### Task 1: Initialize Next.js Project

**Files:**
- Create: `pubmed-assistant/` (new directory with Next.js app)

**Step 1: Create Next.js app**

Run:
```bash
cd /Users/harriswang/Desktop/slide
npx create-next-app@latest pubmed-assistant --typescript --tailwind --eslint --app --src-dir --import-alias "@/*"
```

Select options:
- Would you like to use TypeScript? Yes
- Would you like to use ESLint? Yes
- Would you like to use Tailwind CSS? Yes
- Would you like to use `src/` directory? Yes
- Would you like to use App Router? Yes
- Would you like to customize the default import alias? Yes (@/*)

**Step 2: Verify project structure**

Run:
```bash
ls pubmed-assistant/src/app
```

Expected: `favicon.ico  globals.css  layout.tsx  page.tsx`

**Step 3: Commit**

```bash
cd pubmed-assistant && git init && git add . && git commit -m "chore: initialize Next.js 14 project with TypeScript and Tailwind"
```

---

### Task 2: Setup shadcn/ui

**Files:**
- Modify: `pubmed-assistant/components.json` (created by shadcn)
- Modify: `pubmed-assistant/src/lib/utils.ts` (created by shadcn)
- Modify: `pubmed-assistant/tailwind.config.ts`

**Step 1: Initialize shadcn/ui**

Run:
```bash
cd /Users/harriswang/Desktop/slide/pubmed-assistant
npx shadcn@latest init
```

Select options:
- Which style would you like to use? Default
- Which color would you like to use as base color? Slate
- Do you want to use CSS variables for colors? Yes

**Step 2: Install essential UI components**

Run:
```bash
npx shadcn@latest add button input card form label textarea toast sonner dropdown-menu avatar dialog tabs badge separator scroll-area
```

**Step 3: Verify installation**

Run:
```bash
ls src/components/ui
```

Expected: Multiple component files including `button.tsx`, `input.tsx`, `card.tsx`, etc.

**Step 4: Commit**

```bash
git add . && git commit -m "chore: setup shadcn/ui with essential components"
```

---

### Task 3: Setup Prisma and Database Schema

**Files:**
- Create: `pubmed-assistant/prisma/schema.prisma`
- Create: `pubmed-assistant/src/lib/db.ts`

**Step 1: Install Prisma**

Run:
```bash
cd /Users/harriswang/Desktop/slide/pubmed-assistant
npm install prisma @prisma/client
npx prisma init --datasource-provider sqlite
```

**Step 2: Write database schema**

Replace `prisma/schema.prisma` with:

```prisma
generator client {
  provider = "prisma-client-js"
}

datasource db {
  provider = "sqlite"
  url      = env("DATABASE_URL")
}

model User {
  id            String    @id @default(cuid())
  email         String    @unique
  name          String?
  passwordHash  String?
  image         String?
  emailVerified DateTime?

  accounts      Account[]
  sessions      Session[]
  collections   Collection[]
  tags          Tag[]
  searchHistory SearchHistory[]
  summaries     Summary[]
  apiKeys       UserApiKey[]
  articleTags   ArticleTag[]

  createdAt     DateTime  @default(now())
  updatedAt     DateTime  @updatedAt
}

model Account {
  id                String  @id @default(cuid())
  userId            String
  type              String
  provider          String
  providerAccountId String
  refresh_token     String?
  access_token      String?
  expires_at        Int?
  token_type        String?
  scope             String?
  id_token          String?
  session_state     String?

  user User @relation(fields: [userId], references: [id], onDelete: Cascade)

  @@unique([provider, providerAccountId])
}

model Session {
  id           String   @id @default(cuid())
  sessionToken String   @unique
  userId       String
  expires      DateTime
  user         User     @relation(fields: [userId], references: [id], onDelete: Cascade)
}

model VerificationToken {
  identifier String
  token      String   @unique
  expires    DateTime

  @@unique([identifier, token])
}

model Article {
  id        String    @id @default(cuid())
  pmid      String    @unique
  title     String
  authors   String
  journal   String
  pubDate   DateTime?
  abstract  String?
  meshTerms String?
  doi       String?

  collectionItems CollectionItem[]
  articleTags     ArticleTag[]

  createdAt DateTime @default(now())
}

model Collection {
  id          String   @id @default(cuid())
  userId      String
  user        User     @relation(fields: [userId], references: [id], onDelete: Cascade)
  name        String
  description String?

  items CollectionItem[]

  createdAt DateTime @default(now())
  updatedAt DateTime @updatedAt

  @@unique([userId, name])
}

model CollectionItem {
  id           String     @id @default(cuid())
  collectionId String
  collection   Collection @relation(fields: [collectionId], references: [id], onDelete: Cascade)
  articleId    String
  article      Article    @relation(fields: [articleId], references: [id], onDelete: Cascade)
  notes        String?

  createdAt DateTime @default(now())

  @@unique([collectionId, articleId])
}

model Tag {
  id     String @id @default(cuid())
  userId String
  user   User   @relation(fields: [userId], references: [id], onDelete: Cascade)
  name   String
  color  String @default("#6366f1")

  articleTags ArticleTag[]

  createdAt DateTime @default(now())

  @@unique([userId, name])
}

model ArticleTag {
  id        String  @id @default(cuid())
  tagId     String
  tag       Tag     @relation(fields: [tagId], references: [id], onDelete: Cascade)
  articleId String
  article   Article @relation(fields: [articleId], references: [id], onDelete: Cascade)
  userId    String
  user      User    @relation(fields: [userId], references: [id], onDelete: Cascade)

  @@unique([tagId, articleId, userId])
}

model SearchHistory {
  id          String @id @default(cuid())
  userId      String
  user        User   @relation(fields: [userId], references: [id], onDelete: Cascade)
  query       String
  parsedQuery String?
  resultCount Int    @default(0)

  createdAt DateTime @default(now())
}

model Summary {
  id         String @id @default(cuid())
  userId     String
  user       User   @relation(fields: [userId], references: [id], onDelete: Cascade)
  articleIds String
  content    String
  model      String

  createdAt DateTime @default(now())
}

model UserApiKey {
  id           String @id @default(cuid())
  userId       String
  user         User   @relation(fields: [userId], references: [id], onDelete: Cascade)
  provider     String
  encryptedKey String

  createdAt DateTime @default(now())
  updatedAt DateTime @updatedAt

  @@unique([userId, provider])
}
```

**Step 3: Create Prisma client utility**

Create `src/lib/db.ts`:

```typescript
import { PrismaClient } from "@prisma/client";

const globalForPrisma = globalThis as unknown as {
  prisma: PrismaClient | undefined;
};

export const db =
  globalForPrisma.prisma ??
  new PrismaClient({
    log:
      process.env.NODE_ENV === "development"
        ? ["query", "error", "warn"]
        : ["error"],
  });

if (process.env.NODE_ENV !== "production") globalForPrisma.prisma = db;
```

**Step 4: Generate Prisma client and push schema**

Run:
```bash
npx prisma db push
```

Expected: `Your database is now in sync with your Prisma schema.`

**Step 5: Commit**

```bash
git add . && git commit -m "feat: setup Prisma with SQLite and complete database schema"
```

---

### Task 4: Setup Environment Variables

**Files:**
- Modify: `pubmed-assistant/.env`
- Create: `pubmed-assistant/.env.example`

**Step 1: Update .env file**

Replace `.env` content:

```bash
# Database
DATABASE_URL="file:./dev.db"

# NextAuth
NEXTAUTH_URL="http://localhost:3000"
NEXTAUTH_SECRET="your-development-secret-change-in-production"

# Google OAuth (optional - for Google sign-in)
GOOGLE_CLIENT_ID=""
GOOGLE_CLIENT_SECRET=""

# NCBI API (optional - for better rate limits)
NCBI_API_KEY=""

# Encryption key for API keys (32 bytes hex)
ENCRYPTION_KEY="0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef"
```

**Step 2: Create .env.example**

Create `.env.example`:

```bash
# Database
DATABASE_URL="file:./dev.db"

# NextAuth
NEXTAUTH_URL="http://localhost:3000"
NEXTAUTH_SECRET=""

# Google OAuth (optional)
GOOGLE_CLIENT_ID=""
GOOGLE_CLIENT_SECRET=""

# NCBI API (optional)
NCBI_API_KEY=""

# Encryption key for API keys (32 bytes hex)
ENCRYPTION_KEY=""
```

**Step 3: Add .env to .gitignore (verify)**

Check `.gitignore` contains `.env*` entries (Next.js includes this by default).

**Step 4: Commit**

```bash
git add .env.example .gitignore && git commit -m "chore: setup environment variables template"
```

---

### Task 5: Setup NextAuth.js Authentication

**Files:**
- Create: `pubmed-assistant/src/lib/auth.ts`
- Create: `pubmed-assistant/src/app/api/auth/[...nextauth]/route.ts`
- Create: `pubmed-assistant/src/types/next-auth.d.ts`

**Step 1: Install NextAuth and dependencies**

Run:
```bash
npm install next-auth@beta @auth/prisma-adapter bcryptjs
npm install -D @types/bcryptjs
```

**Step 2: Create auth configuration**

Create `src/lib/auth.ts`:

```typescript
import { PrismaAdapter } from "@auth/prisma-adapter";
import NextAuth from "next-auth";
import CredentialsProvider from "next-auth/providers/credentials";
import GoogleProvider from "next-auth/providers/google";
import bcrypt from "bcryptjs";
import { db } from "./db";

export const { handlers, signIn, signOut, auth } = NextAuth({
  adapter: PrismaAdapter(db),
  session: {
    strategy: "jwt",
  },
  pages: {
    signIn: "/login",
  },
  providers: [
    GoogleProvider({
      clientId: process.env.GOOGLE_CLIENT_ID ?? "",
      clientSecret: process.env.GOOGLE_CLIENT_SECRET ?? "",
    }),
    CredentialsProvider({
      name: "credentials",
      credentials: {
        email: { label: "Email", type: "email" },
        password: { label: "Password", type: "password" },
      },
      async authorize(credentials) {
        if (!credentials?.email || !credentials?.password) {
          return null;
        }

        const user = await db.user.findUnique({
          where: { email: credentials.email as string },
        });

        if (!user || !user.passwordHash) {
          return null;
        }

        const isValid = await bcrypt.compare(
          credentials.password as string,
          user.passwordHash
        );

        if (!isValid) {
          return null;
        }

        return {
          id: user.id,
          email: user.email,
          name: user.name,
          image: user.image,
        };
      },
    }),
  ],
  callbacks: {
    async jwt({ token, user }) {
      if (user) {
        token.id = user.id;
      }
      return token;
    },
    async session({ session, token }) {
      if (session.user) {
        session.user.id = token.id as string;
      }
      return session;
    },
  },
});
```

**Step 3: Create auth API route**

Create `src/app/api/auth/[...nextauth]/route.ts`:

```typescript
import { handlers } from "@/lib/auth";

export const { GET, POST } = handlers;
```

**Step 4: Create NextAuth type declarations**

Create `src/types/next-auth.d.ts`:

```typescript
import { DefaultSession, DefaultUser } from "next-auth";
import { JWT, DefaultJWT } from "next-auth/jwt";

declare module "next-auth" {
  interface Session {
    user: {
      id: string;
    } & DefaultSession["user"];
  }

  interface User extends DefaultUser {
    id: string;
  }
}

declare module "next-auth/jwt" {
  interface JWT extends DefaultJWT {
    id: string;
  }
}
```

**Step 5: Commit**

```bash
git add . && git commit -m "feat: setup NextAuth.js with credentials and Google providers"
```

---

## Phase 2: Core UI Layout

### Task 6: Create Base Layout and Navigation

**Files:**
- Modify: `pubmed-assistant/src/app/layout.tsx`
- Modify: `pubmed-assistant/src/app/globals.css`
- Create: `pubmed-assistant/src/components/layout/header.tsx`
- Create: `pubmed-assistant/src/components/layout/user-menu.tsx`
- Create: `pubmed-assistant/src/components/providers.tsx`

**Step 1: Install additional dependencies**

Run:
```bash
npm install lucide-react
```

**Step 2: Create providers wrapper**

Create `src/components/providers.tsx`:

```typescript
"use client";

import { SessionProvider } from "next-auth/react";
import { Toaster } from "@/components/ui/sonner";

export function Providers({ children }: { children: React.ReactNode }) {
  return (
    <SessionProvider>
      {children}
      <Toaster position="top-right" />
    </SessionProvider>
  );
}
```

**Step 3: Create user menu component**

Create `src/components/layout/user-menu.tsx`:

```typescript
"use client";

import { useSession, signOut } from "next-auth/react";
import Link from "next/link";
import { LogOut, Settings, User } from "lucide-react";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";

export function UserMenu() {
  const { data: session } = useSession();

  if (!session?.user) {
    return (
      <div className="flex items-center gap-2">
        <Link href="/login">
          <Button variant="ghost" size="sm">
            Sign In
          </Button>
        </Link>
        <Link href="/register">
          <Button size="sm">Sign Up</Button>
        </Link>
      </div>
    );
  }

  const initials = session.user.name
    ?.split(" ")
    .map((n) => n[0])
    .join("")
    .toUpperCase() ?? session.user.email?.[0].toUpperCase() ?? "U";

  return (
    <DropdownMenu>
      <DropdownMenuTrigger asChild>
        <Button variant="ghost" className="relative h-8 w-8 rounded-full">
          <Avatar className="h-8 w-8">
            <AvatarImage src={session.user.image ?? ""} alt={session.user.name ?? ""} />
            <AvatarFallback>{initials}</AvatarFallback>
          </Avatar>
        </Button>
      </DropdownMenuTrigger>
      <DropdownMenuContent className="w-56" align="end" forceMount>
        <div className="flex items-center justify-start gap-2 p-2">
          <div className="flex flex-col space-y-1 leading-none">
            {session.user.name && (
              <p className="font-medium">{session.user.name}</p>
            )}
            {session.user.email && (
              <p className="w-[200px] truncate text-sm text-muted-foreground">
                {session.user.email}
              </p>
            )}
          </div>
        </div>
        <DropdownMenuSeparator />
        <DropdownMenuItem asChild>
          <Link href="/settings" className="cursor-pointer">
            <Settings className="mr-2 h-4 w-4" />
            Settings
          </Link>
        </DropdownMenuItem>
        <DropdownMenuSeparator />
        <DropdownMenuItem
          className="cursor-pointer text-red-600"
          onClick={() => signOut({ callbackUrl: "/" })}
        >
          <LogOut className="mr-2 h-4 w-4" />
          Sign out
        </DropdownMenuItem>
      </DropdownMenuContent>
    </DropdownMenu>
  );
}
```

**Step 4: Create header component**

Create `src/components/layout/header.tsx`:

```typescript
import Link from "next/link";
import { FlaskConical, Library, BarChart3 } from "lucide-react";
import { UserMenu } from "./user-menu";

export function Header() {
  return (
    <header className="sticky top-0 z-50 w-full border-b bg-background/95 backdrop-blur supports-[backdrop-filter]:bg-background/60">
      <div className="container flex h-14 items-center">
        <div className="mr-4 flex">
          <Link href="/" className="mr-6 flex items-center space-x-2">
            <FlaskConical className="h-6 w-6" />
            <span className="font-bold">PubMed Assistant</span>
          </Link>
          <nav className="flex items-center space-x-6 text-sm font-medium">
            <Link
              href="/search"
              className="transition-colors hover:text-foreground/80 text-foreground/60"
            >
              Search
            </Link>
            <Link
              href="/library"
              className="transition-colors hover:text-foreground/80 text-foreground/60"
            >
              <span className="flex items-center gap-1">
                <Library className="h-4 w-4" />
                Library
              </span>
            </Link>
            <Link
              href="/analysis"
              className="transition-colors hover:text-foreground/80 text-foreground/60"
            >
              <span className="flex items-center gap-1">
                <BarChart3 className="h-4 w-4" />
                Analysis
              </span>
            </Link>
          </nav>
        </div>
        <div className="flex flex-1 items-center justify-end space-x-2">
          <UserMenu />
        </div>
      </div>
    </header>
  );
}
```

**Step 5: Update root layout**

Replace `src/app/layout.tsx`:

```typescript
import type { Metadata } from "next";
import { Inter } from "next/font/google";
import "./globals.css";
import { Providers } from "@/components/providers";
import { Header } from "@/components/layout/header";

const inter = Inter({ subsets: ["latin"] });

export const metadata: Metadata = {
  title: "PubMed Research Assistant",
  description: "AI-powered literature research assistant for PubMed",
};

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode;
}>) {
  return (
    <html lang="en">
      <body className={inter.className}>
        <Providers>
          <div className="relative flex min-h-screen flex-col">
            <Header />
            <main className="flex-1">{children}</main>
          </div>
        </Providers>
      </body>
    </html>
  );
}
```

**Step 6: Verify app runs**

Run:
```bash
npm run dev
```

Visit `http://localhost:3000` - should see header with navigation.

**Step 7: Commit**

```bash
git add . && git commit -m "feat: add base layout with header and navigation"
```

---

### Task 7: Create Authentication Pages

**Files:**
- Create: `pubmed-assistant/src/app/(auth)/login/page.tsx`
- Create: `pubmed-assistant/src/app/(auth)/register/page.tsx`
- Create: `pubmed-assistant/src/app/(auth)/layout.tsx`
- Create: `pubmed-assistant/src/app/api/register/route.ts`

**Step 1: Create auth layout**

Create `src/app/(auth)/layout.tsx`:

```typescript
export default function AuthLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <div className="container flex h-[calc(100vh-3.5rem)] w-full flex-col items-center justify-center">
      {children}
    </div>
  );
}
```

**Step 2: Create login page**

Create `src/app/(auth)/login/page.tsx`:

```typescript
"use client";

import { useState } from "react";
import { signIn } from "next-auth/react";
import { useRouter, useSearchParams } from "next/navigation";
import Link from "next/link";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { toast } from "sonner";
import { Loader2 } from "lucide-react";

export default function LoginPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const callbackUrl = searchParams.get("callbackUrl") || "/search";
  const [isLoading, setIsLoading] = useState(false);

  async function onSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setIsLoading(true);

    const formData = new FormData(e.currentTarget);
    const email = formData.get("email") as string;
    const password = formData.get("password") as string;

    try {
      const result = await signIn("credentials", {
        email,
        password,
        redirect: false,
      });

      if (result?.error) {
        toast.error("Invalid email or password");
        return;
      }

      router.push(callbackUrl);
      router.refresh();
    } catch (error) {
      toast.error("Something went wrong");
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <Card className="w-full max-w-md">
      <CardHeader className="space-y-1">
        <CardTitle className="text-2xl">Sign in</CardTitle>
        <CardDescription>
          Enter your email and password to sign in
        </CardDescription>
      </CardHeader>
      <form onSubmit={onSubmit}>
        <CardContent className="grid gap-4">
          <div className="grid gap-2">
            <Label htmlFor="email">Email</Label>
            <Input
              id="email"
              name="email"
              type="email"
              placeholder="name@example.com"
              required
              disabled={isLoading}
            />
          </div>
          <div className="grid gap-2">
            <Label htmlFor="password">Password</Label>
            <Input
              id="password"
              name="password"
              type="password"
              required
              disabled={isLoading}
            />
          </div>
        </CardContent>
        <CardFooter className="flex flex-col gap-4">
          <Button className="w-full" type="submit" disabled={isLoading}>
            {isLoading && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            Sign in
          </Button>
          <p className="text-center text-sm text-muted-foreground">
            Don&apos;t have an account?{" "}
            <Link href="/register" className="underline hover:text-primary">
              Sign up
            </Link>
          </p>
        </CardFooter>
      </form>
    </Card>
  );
}
```

**Step 3: Create register page**

Create `src/app/(auth)/register/page.tsx`:

```typescript
"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import Link from "next/link";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Card,
  CardContent,
  CardDescription,
  CardFooter,
  CardHeader,
  CardTitle,
} from "@/components/ui/card";
import { toast } from "sonner";
import { Loader2 } from "lucide-react";

export default function RegisterPage() {
  const router = useRouter();
  const [isLoading, setIsLoading] = useState(false);

  async function onSubmit(e: React.FormEvent<HTMLFormElement>) {
    e.preventDefault();
    setIsLoading(true);

    const formData = new FormData(e.currentTarget);
    const name = formData.get("name") as string;
    const email = formData.get("email") as string;
    const password = formData.get("password") as string;

    try {
      const response = await fetch("/api/register", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ name, email, password }),
      });

      if (!response.ok) {
        const data = await response.json();
        toast.error(data.error || "Registration failed");
        return;
      }

      toast.success("Account created! Please sign in.");
      router.push("/login");
    } catch (error) {
      toast.error("Something went wrong");
    } finally {
      setIsLoading(false);
    }
  }

  return (
    <Card className="w-full max-w-md">
      <CardHeader className="space-y-1">
        <CardTitle className="text-2xl">Create an account</CardTitle>
        <CardDescription>
          Enter your details to create your account
        </CardDescription>
      </CardHeader>
      <form onSubmit={onSubmit}>
        <CardContent className="grid gap-4">
          <div className="grid gap-2">
            <Label htmlFor="name">Name</Label>
            <Input
              id="name"
              name="name"
              type="text"
              placeholder="John Doe"
              required
              disabled={isLoading}
            />
          </div>
          <div className="grid gap-2">
            <Label htmlFor="email">Email</Label>
            <Input
              id="email"
              name="email"
              type="email"
              placeholder="name@example.com"
              required
              disabled={isLoading}
            />
          </div>
          <div className="grid gap-2">
            <Label htmlFor="password">Password</Label>
            <Input
              id="password"
              name="password"
              type="password"
              required
              minLength={8}
              disabled={isLoading}
            />
          </div>
        </CardContent>
        <CardFooter className="flex flex-col gap-4">
          <Button className="w-full" type="submit" disabled={isLoading}>
            {isLoading && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
            Create account
          </Button>
          <p className="text-center text-sm text-muted-foreground">
            Already have an account?{" "}
            <Link href="/login" className="underline hover:text-primary">
              Sign in
            </Link>
          </p>
        </CardFooter>
      </form>
    </Card>
  );
}
```

**Step 4: Create register API route**

Create `src/app/api/register/route.ts`:

```typescript
import { NextResponse } from "next/server";
import bcrypt from "bcryptjs";
import { db } from "@/lib/db";

export async function POST(req: Request) {
  try {
    const { name, email, password } = await req.json();

    if (!email || !password) {
      return NextResponse.json(
        { error: "Email and password are required" },
        { status: 400 }
      );
    }

    const existingUser = await db.user.findUnique({
      where: { email },
    });

    if (existingUser) {
      return NextResponse.json(
        { error: "Email already registered" },
        { status: 400 }
      );
    }

    const passwordHash = await bcrypt.hash(password, 12);

    const user = await db.user.create({
      data: {
        name,
        email,
        passwordHash,
      },
    });

    // Create default collection for the user
    await db.collection.create({
      data: {
        userId: user.id,
        name: "My Library",
        description: "Default collection",
      },
    });

    return NextResponse.json({ success: true });
  } catch (error) {
    console.error("Registration error:", error);
    return NextResponse.json(
      { error: "Something went wrong" },
      { status: 500 }
    );
  }
}
```

**Step 5: Test registration and login**

Run:
```bash
npm run dev
```

1. Visit `http://localhost:3000/register`
2. Create an account
3. Sign in at `http://localhost:3000/login`

**Step 6: Commit**

```bash
git add . && git commit -m "feat: add authentication pages (login/register)"
```

---

## Phase 3: PubMed Integration

### Task 8: Create PubMed API Service

**Files:**
- Create: `pubmed-assistant/src/lib/pubmed.ts`
- Create: `pubmed-assistant/src/types/pubmed.ts`

**Step 1: Create PubMed types**

Create `src/types/pubmed.ts`:

```typescript
export interface PubMedArticle {
  pmid: string;
  title: string;
  authors: string[];
  journal: string;
  pubDate: string;
  abstract: string;
  meshTerms: string[];
  doi: string | null;
}

export interface PubMedSearchResult {
  count: number;
  ids: string[];
  webEnv?: string;
  queryKey?: string;
}

export interface PubMedSearchParams {
  query: string;
  maxResults?: number;
  sortBy?: "relevance" | "pub_date";
  minDate?: string;
  maxDate?: string;
}
```

**Step 2: Create PubMed API service**

Create `src/lib/pubmed.ts`:

```typescript
import { PubMedArticle, PubMedSearchResult, PubMedSearchParams } from "@/types/pubmed";

const BASE_URL = "https://eutils.ncbi.nlm.nih.gov/entrez/eutils";
const API_KEY = process.env.NCBI_API_KEY;

function buildUrl(endpoint: string, params: Record<string, string>): string {
  const url = new URL(`${BASE_URL}/${endpoint}`);
  Object.entries(params).forEach(([key, value]) => {
    if (value) url.searchParams.append(key, value);
  });
  if (API_KEY) {
    url.searchParams.append("api_key", API_KEY);
  }
  return url.toString();
}

export async function searchPubMed(params: PubMedSearchParams): Promise<PubMedSearchResult> {
  const { query, maxResults = 20, sortBy = "relevance", minDate, maxDate } = params;

  const searchParams: Record<string, string> = {
    db: "pubmed",
    term: query,
    retmax: String(maxResults),
    retmode: "json",
    usehistory: "y",
    sort: sortBy === "pub_date" ? "pub_date" : "relevance",
  };

  if (minDate) searchParams.mindate = minDate;
  if (maxDate) searchParams.maxdate = maxDate;
  if (minDate || maxDate) searchParams.datetype = "pdat";

  const url = buildUrl("esearch.fcgi", searchParams);
  const response = await fetch(url);

  if (!response.ok) {
    throw new Error(`PubMed search failed: ${response.statusText}`);
  }

  const data = await response.json();
  const result = data.esearchresult;

  return {
    count: parseInt(result.count, 10),
    ids: result.idlist || [],
    webEnv: result.webenv,
    queryKey: result.querykey,
  };
}

export async function fetchArticles(pmids: string[]): Promise<PubMedArticle[]> {
  if (pmids.length === 0) return [];

  const url = buildUrl("efetch.fcgi", {
    db: "pubmed",
    id: pmids.join(","),
    rettype: "xml",
    retmode: "xml",
  });

  const response = await fetch(url);

  if (!response.ok) {
    throw new Error(`PubMed fetch failed: ${response.statusText}`);
  }

  const xml = await response.text();
  return parseArticlesXml(xml);
}

function parseArticlesXml(xml: string): PubMedArticle[] {
  const articles: PubMedArticle[] = [];

  // Simple XML parsing using regex (for basic extraction)
  const articleMatches = xml.match(/<PubmedArticle>[\s\S]*?<\/PubmedArticle>/g) || [];

  for (const articleXml of articleMatches) {
    const pmid = extractText(articleXml, /<PMID[^>]*>(\d+)<\/PMID>/);
    const title = extractText(articleXml, /<ArticleTitle>([^<]+)<\/ArticleTitle>/)
      .replace(/&lt;/g, "<")
      .replace(/&gt;/g, ">")
      .replace(/&amp;/g, "&");

    const authors: string[] = [];
    const authorMatches = articleXml.match(/<Author[^>]*>[\s\S]*?<\/Author>/g) || [];
    for (const authorXml of authorMatches) {
      const lastName = extractText(authorXml, /<LastName>([^<]+)<\/LastName>/);
      const foreName = extractText(authorXml, /<ForeName>([^<]+)<\/ForeName>/);
      const initials = extractText(authorXml, /<Initials>([^<]+)<\/Initials>/);
      if (lastName) {
        authors.push(foreName ? `${lastName} ${initials}` : lastName);
      }
    }

    const journal = extractText(articleXml, /<Title>([^<]+)<\/Title>/);

    const year = extractText(articleXml, /<PubDate>[\s\S]*?<Year>(\d+)<\/Year>/);
    const month = extractText(articleXml, /<PubDate>[\s\S]*?<Month>([^<]+)<\/Month>/) || "01";
    const day = extractText(articleXml, /<PubDate>[\s\S]*?<Day>(\d+)<\/Day>/) || "01";
    const pubDate = year ? `${year}-${month.padStart(2, "0")}-${day.padStart(2, "0")}` : "";

    const abstract = extractText(articleXml, /<AbstractText[^>]*>([^<]+)<\/AbstractText>/)
      .replace(/&lt;/g, "<")
      .replace(/&gt;/g, ">")
      .replace(/&amp;/g, "&");

    const meshTerms: string[] = [];
    const meshMatches = articleXml.match(/<DescriptorName[^>]*>([^<]+)<\/DescriptorName>/g) || [];
    for (const mesh of meshMatches) {
      const term = extractText(mesh, />([^<]+)</);
      if (term && !meshTerms.includes(term)) {
        meshTerms.push(term);
      }
    }

    const doi = extractText(articleXml, /<ArticleId IdType="doi">([^<]+)<\/ArticleId>/);

    if (pmid) {
      articles.push({
        pmid,
        title: title || "No title available",
        authors,
        journal: journal || "Unknown journal",
        pubDate,
        abstract: abstract || "",
        meshTerms,
        doi: doi || null,
      });
    }
  }

  return articles;
}

function extractText(xml: string, regex: RegExp): string {
  const match = xml.match(regex);
  return match ? match[1].trim() : "";
}

export async function searchAndFetchArticles(
  params: PubMedSearchParams
): Promise<{ articles: PubMedArticle[]; totalCount: number }> {
  const searchResult = await searchPubMed(params);
  const articles = await fetchArticles(searchResult.ids);

  return {
    articles,
    totalCount: searchResult.count,
  };
}
```

**Step 3: Commit**

```bash
git add . && git commit -m "feat: add PubMed API service with search and fetch"
```

---

### Task 9: Create Search API Route

**Files:**
- Create: `pubmed-assistant/src/app/api/search/route.ts`

**Step 1: Create search API route**

Create `src/app/api/search/route.ts`:

```typescript
import { NextResponse } from "next/server";
import { auth } from "@/lib/auth";
import { db } from "@/lib/db";
import { searchAndFetchArticles } from "@/lib/pubmed";

export async function POST(req: Request) {
  try {
    const session = await auth();
    const { query, maxResults = 20, sortBy = "relevance" } = await req.json();

    if (!query) {
      return NextResponse.json(
        { error: "Query is required" },
        { status: 400 }
      );
    }

    const { articles, totalCount } = await searchAndFetchArticles({
      query,
      maxResults,
      sortBy,
    });

    // Save search history if user is logged in
    if (session?.user?.id) {
      await db.searchHistory.create({
        data: {
          userId: session.user.id,
          query,
          parsedQuery: query,
          resultCount: totalCount,
        },
      });
    }

    return NextResponse.json({
      articles,
      totalCount,
      query,
    });
  } catch (error) {
    console.error("Search error:", error);
    return NextResponse.json(
      { error: "Search failed" },
      { status: 500 }
    );
  }
}
```

**Step 2: Commit**

```bash
git add . && git commit -m "feat: add search API route with history tracking"
```

---

### Task 10: Create Search Page UI

**Files:**
- Create: `pubmed-assistant/src/app/(main)/search/page.tsx`
- Create: `pubmed-assistant/src/components/search/search-form.tsx`
- Create: `pubmed-assistant/src/components/search/article-card.tsx`
- Create: `pubmed-assistant/src/components/search/article-list.tsx`
- Create: `pubmed-assistant/src/app/(main)/layout.tsx`

**Step 1: Create main layout**

Create `src/app/(main)/layout.tsx`:

```typescript
export default function MainLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <div className="container py-6">
      {children}
    </div>
  );
}
```

**Step 2: Create search form component**

Create `src/components/search/search-form.tsx`:

```typescript
"use client";

import { useState } from "react";
import { Search, Loader2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Textarea } from "@/components/ui/textarea";

interface SearchFormProps {
  onSearch: (query: string) => void;
  isLoading: boolean;
}

export function SearchForm({ onSearch, isLoading }: SearchFormProps) {
  const [query, setQuery] = useState("");

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (query.trim()) {
      onSearch(query.trim());
    }
  };

  return (
    <form onSubmit={handleSubmit} className="space-y-4">
      <div className="relative">
        <Textarea
          placeholder="Describe what papers you're looking for in natural language...

Example: Find recent clinical trials about mRNA vaccines and their side effects"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          className="min-h-[120px] pr-4 text-base"
          disabled={isLoading}
        />
      </div>
      <div className="flex justify-end">
        <Button type="submit" disabled={isLoading || !query.trim()}>
          {isLoading ? (
            <Loader2 className="mr-2 h-4 w-4 animate-spin" />
          ) : (
            <Search className="mr-2 h-4 w-4" />
          )}
          Search PubMed
        </Button>
      </div>
    </form>
  );
}
```

**Step 3: Create article card component**

Create `src/components/search/article-card.tsx`:

```typescript
"use client";

import { useState } from "react";
import { ExternalLink, BookmarkPlus, FileText, Check } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { PubMedArticle } from "@/types/pubmed";

interface ArticleCardProps {
  article: PubMedArticle;
  onSave?: (article: PubMedArticle) => void;
  onSummarize?: (article: PubMedArticle) => void;
  isSaved?: boolean;
}

export function ArticleCard({ article, onSave, onSummarize, isSaved }: ArticleCardProps) {
  const [showFullAbstract, setShowFullAbstract] = useState(false);
  const pubMedUrl = `https://pubmed.ncbi.nlm.nih.gov/${article.pmid}/`;

  const truncatedAbstract = article.abstract.length > 300
    ? article.abstract.slice(0, 300) + "..."
    : article.abstract;

  return (
    <Card>
      <CardHeader className="pb-2">
        <div className="flex items-start justify-between gap-4">
          <CardTitle className="text-lg leading-tight">
            <a
              href={pubMedUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="hover:text-primary hover:underline"
            >
              {article.title}
            </a>
          </CardTitle>
          <a
            href={pubMedUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="shrink-0"
          >
            <ExternalLink className="h-4 w-4 text-muted-foreground" />
          </a>
        </div>
        <div className="text-sm text-muted-foreground">
          {article.authors.slice(0, 3).join(", ")}
          {article.authors.length > 3 && ", et al."}
        </div>
        <div className="flex items-center gap-2 text-sm text-muted-foreground">
          <span>{article.journal}</span>
          {article.pubDate && (
            <>
              <span>•</span>
              <span>{article.pubDate}</span>
            </>
          )}
          <span>•</span>
          <span>PMID: {article.pmid}</span>
        </div>
      </CardHeader>
      <CardContent className="space-y-4">
        {article.abstract && (
          <div className="text-sm">
            <p className="text-muted-foreground">
              {showFullAbstract ? article.abstract : truncatedAbstract}
            </p>
            {article.abstract.length > 300 && (
              <Button
                variant="link"
                size="sm"
                className="h-auto p-0 text-xs"
                onClick={() => setShowFullAbstract(!showFullAbstract)}
              >
                {showFullAbstract ? "Show less" : "Show more"}
              </Button>
            )}
          </div>
        )}

        {article.meshTerms.length > 0 && (
          <div className="flex flex-wrap gap-1">
            {article.meshTerms.slice(0, 5).map((term) => (
              <Badge key={term} variant="secondary" className="text-xs">
                {term}
              </Badge>
            ))}
            {article.meshTerms.length > 5 && (
              <Badge variant="outline" className="text-xs">
                +{article.meshTerms.length - 5} more
              </Badge>
            )}
          </div>
        )}

        <div className="flex items-center gap-2 pt-2">
          {onSave && (
            <Button
              variant="outline"
              size="sm"
              onClick={() => onSave(article)}
              disabled={isSaved}
            >
              {isSaved ? (
                <Check className="mr-2 h-4 w-4" />
              ) : (
                <BookmarkPlus className="mr-2 h-4 w-4" />
              )}
              {isSaved ? "Saved" : "Save"}
            </Button>
          )}
          {onSummarize && (
            <Button variant="outline" size="sm" onClick={() => onSummarize(article)}>
              <FileText className="mr-2 h-4 w-4" />
              Summarize
            </Button>
          )}
        </div>
      </CardContent>
    </Card>
  );
}
```

**Step 4: Create article list component**

Create `src/components/search/article-list.tsx`:

```typescript
"use client";

import { ArticleCard } from "./article-card";
import { PubMedArticle } from "@/types/pubmed";

interface ArticleListProps {
  articles: PubMedArticle[];
  totalCount: number;
  onSave?: (article: PubMedArticle) => void;
  onSummarize?: (article: PubMedArticle) => void;
  savedPmids?: Set<string>;
}

export function ArticleList({
  articles,
  totalCount,
  onSave,
  onSummarize,
  savedPmids = new Set(),
}: ArticleListProps) {
  if (articles.length === 0) {
    return (
      <div className="text-center py-12 text-muted-foreground">
        No articles found. Try a different search query.
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <div className="text-sm text-muted-foreground">
        Showing {articles.length} of {totalCount.toLocaleString()} results
      </div>
      <div className="space-y-4">
        {articles.map((article) => (
          <ArticleCard
            key={article.pmid}
            article={article}
            onSave={onSave}
            onSummarize={onSummarize}
            isSaved={savedPmids.has(article.pmid)}
          />
        ))}
      </div>
    </div>
  );
}
```

**Step 5: Create search page**

Create `src/app/(main)/search/page.tsx`:

```typescript
"use client";

import { useState } from "react";
import { useSession } from "next-auth/react";
import { SearchForm } from "@/components/search/search-form";
import { ArticleList } from "@/components/search/article-list";
import { PubMedArticle } from "@/types/pubmed";
import { toast } from "sonner";
import { FlaskConical } from "lucide-react";

export default function SearchPage() {
  const { data: session } = useSession();
  const [articles, setArticles] = useState<PubMedArticle[]>([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(false);
  const [hasSearched, setHasSearched] = useState(false);
  const [savedPmids, setSavedPmids] = useState<Set<string>>(new Set());

  const handleSearch = async (query: string) => {
    setIsLoading(true);
    setHasSearched(true);

    try {
      const response = await fetch("/api/search", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ query, maxResults: 20 }),
      });

      if (!response.ok) {
        throw new Error("Search failed");
      }

      const data = await response.json();
      setArticles(data.articles);
      setTotalCount(data.totalCount);
    } catch (error) {
      toast.error("Search failed. Please try again.");
      setArticles([]);
      setTotalCount(0);
    } finally {
      setIsLoading(false);
    }
  };

  const handleSave = async (article: PubMedArticle) => {
    if (!session) {
      toast.error("Please sign in to save articles");
      return;
    }

    try {
      const response = await fetch("/api/library/save", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ article }),
      });

      if (!response.ok) {
        throw new Error("Failed to save");
      }

      setSavedPmids((prev) => new Set([...prev, article.pmid]));
      toast.success("Article saved to library");
    } catch (error) {
      toast.error("Failed to save article");
    }
  };

  const handleSummarize = async (article: PubMedArticle) => {
    if (!session) {
      toast.error("Please sign in to generate summaries");
      return;
    }

    toast.info("Summary feature coming soon!");
  };

  return (
    <div className="space-y-8">
      <div className="space-y-2">
        <h1 className="text-3xl font-bold tracking-tight">Search PubMed</h1>
        <p className="text-muted-foreground">
          Describe what you&apos;re looking for in natural language
        </p>
      </div>

      <SearchForm onSearch={handleSearch} isLoading={isLoading} />

      {!hasSearched ? (
        <div className="flex flex-col items-center justify-center py-12 text-center">
          <FlaskConical className="h-12 w-12 text-muted-foreground mb-4" />
          <h3 className="text-lg font-medium">Start your research</h3>
          <p className="text-muted-foreground max-w-md mt-2">
            Enter a search query above to find relevant biomedical literature from PubMed&apos;s database of over 36 million citations.
          </p>
        </div>
      ) : (
        <ArticleList
          articles={articles}
          totalCount={totalCount}
          onSave={handleSave}
          onSummarize={handleSummarize}
          savedPmids={savedPmids}
        />
      )}
    </div>
  );
}
```

**Step 6: Test search functionality**

Run:
```bash
npm run dev
```

1. Visit `http://localhost:3000/search`
2. Enter a query like "COVID-19 vaccines"
3. Verify results appear

**Step 7: Commit**

```bash
git add . && git commit -m "feat: add search page with PubMed integration"
```

---

### Task 11: Create Library Save API

**Files:**
- Create: `pubmed-assistant/src/app/api/library/save/route.ts`

**Step 1: Create library save API**

Create `src/app/api/library/save/route.ts`:

```typescript
import { NextResponse } from "next/server";
import { auth } from "@/lib/auth";
import { db } from "@/lib/db";
import { PubMedArticle } from "@/types/pubmed";

export async function POST(req: Request) {
  try {
    const session = await auth();

    if (!session?.user?.id) {
      return NextResponse.json(
        { error: "Unauthorized" },
        { status: 401 }
      );
    }

    const { article, collectionId }: { article: PubMedArticle; collectionId?: string } = await req.json();

    if (!article?.pmid) {
      return NextResponse.json(
        { error: "Article is required" },
        { status: 400 }
      );
    }

    // Upsert the article
    const savedArticle = await db.article.upsert({
      where: { pmid: article.pmid },
      update: {},
      create: {
        pmid: article.pmid,
        title: article.title,
        authors: JSON.stringify(article.authors),
        journal: article.journal,
        pubDate: article.pubDate ? new Date(article.pubDate) : null,
        abstract: article.abstract,
        meshTerms: JSON.stringify(article.meshTerms),
        doi: article.doi,
      },
    });

    // Get or create default collection
    let targetCollectionId = collectionId;

    if (!targetCollectionId) {
      const defaultCollection = await db.collection.findFirst({
        where: {
          userId: session.user.id,
          name: "My Library",
        },
      });

      if (defaultCollection) {
        targetCollectionId = defaultCollection.id;
      } else {
        const newCollection = await db.collection.create({
          data: {
            userId: session.user.id,
            name: "My Library",
            description: "Default collection",
          },
        });
        targetCollectionId = newCollection.id;
      }
    }

    // Add to collection (ignore if already exists)
    await db.collectionItem.upsert({
      where: {
        collectionId_articleId: {
          collectionId: targetCollectionId,
          articleId: savedArticle.id,
        },
      },
      update: {},
      create: {
        collectionId: targetCollectionId,
        articleId: savedArticle.id,
      },
    });

    return NextResponse.json({ success: true, articleId: savedArticle.id });
  } catch (error) {
    console.error("Save error:", error);
    return NextResponse.json(
      { error: "Failed to save article" },
      { status: 500 }
    );
  }
}
```

**Step 2: Commit**

```bash
git add . && git commit -m "feat: add library save API endpoint"
```

---

### Task 12: Create Library Page

**Files:**
- Create: `pubmed-assistant/src/app/(main)/library/page.tsx`
- Create: `pubmed-assistant/src/app/api/library/route.ts`
- Create: `pubmed-assistant/src/components/library/saved-article-card.tsx`

**Step 1: Create library API route**

Create `src/app/api/library/route.ts`:

```typescript
import { NextResponse } from "next/server";
import { auth } from "@/lib/auth";
import { db } from "@/lib/db";

export async function GET() {
  try {
    const session = await auth();

    if (!session?.user?.id) {
      return NextResponse.json(
        { error: "Unauthorized" },
        { status: 401 }
      );
    }

    const collections = await db.collection.findMany({
      where: { userId: session.user.id },
      include: {
        items: {
          include: {
            article: true,
          },
          orderBy: {
            createdAt: "desc",
          },
        },
      },
      orderBy: {
        createdAt: "asc",
      },
    });

    return NextResponse.json({ collections });
  } catch (error) {
    console.error("Library fetch error:", error);
    return NextResponse.json(
      { error: "Failed to fetch library" },
      { status: 500 }
    );
  }
}
```

**Step 2: Create saved article card**

Create `src/components/library/saved-article-card.tsx`:

```typescript
"use client";

import { ExternalLink, Trash2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";

interface SavedArticle {
  id: string;
  pmid: string;
  title: string;
  authors: string;
  journal: string;
  pubDate: string | null;
  abstract: string | null;
}

interface SavedArticleCardProps {
  article: SavedArticle;
  onRemove: (articleId: string) => void;
}

export function SavedArticleCard({ article, onRemove }: SavedArticleCardProps) {
  const pubMedUrl = `https://pubmed.ncbi.nlm.nih.gov/${article.pmid}/`;
  const authors = JSON.parse(article.authors) as string[];

  return (
    <Card>
      <CardHeader className="pb-2">
        <div className="flex items-start justify-between gap-4">
          <CardTitle className="text-base leading-tight">
            <a
              href={pubMedUrl}
              target="_blank"
              rel="noopener noreferrer"
              className="hover:text-primary hover:underline"
            >
              {article.title}
            </a>
          </CardTitle>
          <a
            href={pubMedUrl}
            target="_blank"
            rel="noopener noreferrer"
            className="shrink-0"
          >
            <ExternalLink className="h-4 w-4 text-muted-foreground" />
          </a>
        </div>
        <div className="text-sm text-muted-foreground">
          {authors.slice(0, 3).join(", ")}
          {authors.length > 3 && ", et al."}
        </div>
        <div className="flex items-center gap-2 text-xs text-muted-foreground">
          <span>{article.journal}</span>
          {article.pubDate && (
            <>
              <span>•</span>
              <span>{new Date(article.pubDate).toLocaleDateString()}</span>
            </>
          )}
        </div>
      </CardHeader>
      <CardContent>
        <div className="flex items-center gap-2">
          <Button
            variant="ghost"
            size="sm"
            className="text-destructive hover:text-destructive"
            onClick={() => onRemove(article.id)}
          >
            <Trash2 className="mr-2 h-4 w-4" />
            Remove
          </Button>
        </div>
      </CardContent>
    </Card>
  );
}
```

**Step 3: Create library page**

Create `src/app/(main)/library/page.tsx`:

```typescript
"use client";

import { useEffect, useState } from "react";
import { useSession } from "next-auth/react";
import { useRouter } from "next/navigation";
import { SavedArticleCard } from "@/components/library/saved-article-card";
import { toast } from "sonner";
import { Library, Loader2 } from "lucide-react";

interface Article {
  id: string;
  pmid: string;
  title: string;
  authors: string;
  journal: string;
  pubDate: string | null;
  abstract: string | null;
}

interface CollectionItem {
  id: string;
  article: Article;
}

interface Collection {
  id: string;
  name: string;
  description: string | null;
  items: CollectionItem[];
}

export default function LibraryPage() {
  const { data: session, status } = useSession();
  const router = useRouter();
  const [collections, setCollections] = useState<Collection[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    if (status === "unauthenticated") {
      router.push("/login?callbackUrl=/library");
      return;
    }

    if (status === "authenticated") {
      fetchLibrary();
    }
  }, [status, router]);

  const fetchLibrary = async () => {
    try {
      const response = await fetch("/api/library");
      if (!response.ok) throw new Error("Failed to fetch");
      const data = await response.json();
      setCollections(data.collections);
    } catch (error) {
      toast.error("Failed to load library");
    } finally {
      setIsLoading(false);
    }
  };

  const handleRemove = async (articleId: string) => {
    try {
      const response = await fetch(`/api/library/remove`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ articleId }),
      });

      if (!response.ok) throw new Error("Failed to remove");

      // Update local state
      setCollections((prev) =>
        prev.map((col) => ({
          ...col,
          items: col.items.filter((item) => item.article.id !== articleId),
        }))
      );
      toast.success("Article removed from library");
    } catch (error) {
      toast.error("Failed to remove article");
    }
  };

  if (status === "loading" || isLoading) {
    return (
      <div className="flex items-center justify-center py-12">
        <Loader2 className="h-8 w-8 animate-spin text-muted-foreground" />
      </div>
    );
  }

  const allArticles = collections.flatMap((col) => col.items);

  return (
    <div className="space-y-8">
      <div className="space-y-2">
        <h1 className="text-3xl font-bold tracking-tight">My Library</h1>
        <p className="text-muted-foreground">
          Your saved articles and collections
        </p>
      </div>

      {allArticles.length === 0 ? (
        <div className="flex flex-col items-center justify-center py-12 text-center">
          <Library className="h-12 w-12 text-muted-foreground mb-4" />
          <h3 className="text-lg font-medium">Your library is empty</h3>
          <p className="text-muted-foreground max-w-md mt-2">
            Save articles from your search results to build your personal research library.
          </p>
        </div>
      ) : (
        <div className="space-y-4">
          <p className="text-sm text-muted-foreground">
            {allArticles.length} article{allArticles.length !== 1 ? "s" : ""} saved
          </p>
          <div className="grid gap-4 md:grid-cols-2">
            {allArticles.map((item) => (
              <SavedArticleCard
                key={item.id}
                article={item.article}
                onRemove={handleRemove}
              />
            ))}
          </div>
        </div>
      )}
    </div>
  );
}
```

**Step 4: Create remove API**

Create `src/app/api/library/remove/route.ts`:

```typescript
import { NextResponse } from "next/server";
import { auth } from "@/lib/auth";
import { db } from "@/lib/db";

export async function POST(req: Request) {
  try {
    const session = await auth();

    if (!session?.user?.id) {
      return NextResponse.json(
        { error: "Unauthorized" },
        { status: 401 }
      );
    }

    const { articleId } = await req.json();

    if (!articleId) {
      return NextResponse.json(
        { error: "Article ID is required" },
        { status: 400 }
      );
    }

    // Remove from all user's collections
    await db.collectionItem.deleteMany({
      where: {
        articleId,
        collection: {
          userId: session.user.id,
        },
      },
    });

    return NextResponse.json({ success: true });
  } catch (error) {
    console.error("Remove error:", error);
    return NextResponse.json(
      { error: "Failed to remove article" },
      { status: 500 }
    );
  }
}
```

**Step 5: Commit**

```bash
git add . && git commit -m "feat: add library page with saved articles management"
```

---

### Task 13: Create Home Page

**Files:**
- Modify: `pubmed-assistant/src/app/page.tsx`

**Step 1: Update home page**

Replace `src/app/page.tsx`:

```typescript
import Link from "next/link";
import { Button } from "@/components/ui/button";
import { FlaskConical, Search, Library, BarChart3, Sparkles } from "lucide-react";

export default function HomePage() {
  return (
    <div className="container">
      <section className="space-y-6 pb-8 pt-6 md:pb-12 md:pt-10 lg:py-32">
        <div className="flex max-w-[64rem] flex-col items-center gap-4 text-center mx-auto">
          <FlaskConical className="h-16 w-16" />
          <h1 className="font-bold text-3xl sm:text-5xl md:text-6xl lg:text-7xl">
            PubMed Research Assistant
          </h1>
          <p className="max-w-[42rem] leading-normal text-muted-foreground sm:text-xl sm:leading-8">
            Search PubMed with natural language. Let AI help you find, organize, and understand biomedical literature.
          </p>
          <div className="space-x-4">
            <Link href="/search">
              <Button size="lg">
                <Search className="mr-2 h-4 w-4" />
                Start Searching
              </Button>
            </Link>
            <Link href="/register">
              <Button variant="outline" size="lg">
                Create Account
              </Button>
            </Link>
          </div>
        </div>
      </section>

      <section className="container space-y-6 py-8 md:py-12 lg:py-24">
        <div className="mx-auto grid justify-center gap-4 sm:grid-cols-2 md:max-w-[64rem] md:grid-cols-3">
          <div className="relative overflow-hidden rounded-lg border bg-background p-6">
            <div className="flex h-12 w-12 items-center justify-center rounded-full bg-primary/10">
              <Sparkles className="h-6 w-6 text-primary" />
            </div>
            <div className="mt-4 space-y-2">
              <h3 className="font-bold">Smart Search</h3>
              <p className="text-sm text-muted-foreground">
                Describe what you need in plain language. AI converts your query into optimized PubMed search terms.
              </p>
            </div>
          </div>
          <div className="relative overflow-hidden rounded-lg border bg-background p-6">
            <div className="flex h-12 w-12 items-center justify-center rounded-full bg-primary/10">
              <Library className="h-6 w-6 text-primary" />
            </div>
            <div className="mt-4 space-y-2">
              <h3 className="font-bold">Personal Library</h3>
              <p className="text-sm text-muted-foreground">
                Save articles, organize into collections, and build your research library over time.
              </p>
            </div>
          </div>
          <div className="relative overflow-hidden rounded-lg border bg-background p-6">
            <div className="flex h-12 w-12 items-center justify-center rounded-full bg-primary/10">
              <BarChart3 className="h-6 w-6 text-primary" />
            </div>
            <div className="mt-4 space-y-2">
              <h3 className="font-bold">AI Summaries</h3>
              <p className="text-sm text-muted-foreground">
                Generate structured summaries of papers. Understand key findings without reading the full text.
              </p>
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
```

**Step 2: Commit**

```bash
git add . && git commit -m "feat: add landing home page"
```

---

### Task 14: Final Testing and Cleanup

**Step 1: Run the application**

Run:
```bash
npm run dev
```

**Step 2: Test all features**

1. Visit home page - verify layout and navigation
2. Register a new account
3. Login with the account
4. Search for articles
5. Save articles to library
6. View library

**Step 3: Run lint**

```bash
npm run lint
```

Fix any lint errors if present.

**Step 4: Final commit**

```bash
git add . && git commit -m "chore: final cleanup and testing"
```

**Step 5: View git log**

```bash
git log --oneline
```

---

## Summary

**MVP Features Completed:**
- [x] Project setup (Next.js 14 + TypeScript + Tailwind + shadcn/ui)
- [x] Database schema (Prisma + SQLite)
- [x] Authentication (NextAuth.js with credentials)
- [x] PubMed API integration (search + fetch)
- [x] Search page with results display
- [x] Library management (save/remove articles)
- [x] Home page with feature overview

**Next Phase (Phase 2) will include:**
- [ ] AI-powered query transformation (LLM integration)
- [ ] AI article summarization
- [ ] Trend analysis with charts
- [ ] Tag system
- [ ] Export functionality (BibTeX/RIS)
