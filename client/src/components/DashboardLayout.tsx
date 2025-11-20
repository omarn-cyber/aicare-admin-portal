import { cn } from "@/lib/utils";
import {
  LayoutDashboard,
  Database,
  Workflow,
  FileText,
  Wrench,
  Users,
  Building2,
  Shield,
  Activity,
  Menu,
  X,
  LogOut,
  Settings,
  Brain,
  Code,
} from "lucide-react";
import { useState } from "react";
import { Link, useLocation } from "wouter";
import { useAuth } from "@/contexts/AuthContext";
import { toast } from "sonner";
import { Button } from "./ui/button";
import { APP_TITLE } from "@/const";

interface NavItem {
  title: string;
  href: string;
  icon: React.ComponentType<{ className?: string }>;
  children?: NavItem[];
}

const navigation: NavItem[] = [
  {
    title: "Dashboard",
    href: "/",
    icon: LayoutDashboard,
  },
  {
    title: "API Registry",
    href: "/api-registry",
    icon: Code,
  },
  {
    title: "UIL Management",
    href: "/uil",
    icon: Database,
    children: [
      { title: "API Definitions", href: "/uil/api-definitions", icon: Database },
      { title: "Integration Profiles", href: "/uil/integration-profiles", icon: Database },
    ],
  },
  {
    title: "ACE Registry",
    href: "/ace",
    icon: FileText,
    children: [
      { title: "Prompts", href: "/ace/prompts", icon: FileText },
      { title: "Tools", href: "/ace/tools", icon: Wrench },
      { title: "Workflows", href: "/ace/workflows", icon: Workflow },
    ],
  },
  {
    title: "Workflow Assignments",
    href: "/assignments",
    icon: Shield,
  },
  {
    title: "User Management",
    href: "/users/list",
    icon: Users,
    children: [
      { title: "Users", href: "/users/list", icon: Users },
      { title: "Facilities", href: "/facilities", icon: Building2 },
      { title: "Roles", href: "/roles", icon: Shield },
    ],
  },
  {
    title: "Audit Logs",
    href: "/audit-logs",
    icon: Activity,
  },
  {
    title: "Settings",
    href: "/settings",
    icon: Settings,
    children: [
      { title: "LLM Providers", href: "/settings/llm-providers", icon: Brain },
    ],
  },
];

interface DashboardLayoutProps {
  children: React.ReactNode;
}

export default function DashboardLayout({ children }: DashboardLayoutProps) {
  const [location] = useLocation();
  const [, setLocation] = useLocation();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const { user, logout } = useAuth();

  const handleLogout = () => {
    logout();
    toast.success('Logged out successfully');
    setLocation('/login');
  };

  const isActive = (href: string) => {
    if (href === "/") {
      return location === "/";
    }
    return location.startsWith(href);
  };

  return (
    <div className="min-h-screen bg-background">
      {/* Mobile sidebar backdrop */}
      {sidebarOpen && (
        <div
          className="fixed inset-0 bg-black/50 z-40 lg:hidden"
          onClick={() => setSidebarOpen(false)}
        />
      )}

      {/* Sidebar */}
      <aside
        className={cn(
          "fixed top-0 left-0 z-50 h-screen w-64 bg-card border-r border-border transition-transform lg:translate-x-0",
          sidebarOpen ? "translate-x-0" : "-translate-x-full"
        )}
      >
        <div className="flex flex-col h-full">
          {/* Logo */}
          <div className="flex items-center justify-between h-16 px-6 border-b border-border">
            <h1 className="text-lg font-semibold text-foreground">{APP_TITLE}</h1>
            <Button
              variant="ghost"
              size="icon"
              className="lg:hidden"
              onClick={() => setSidebarOpen(false)}
            >
              <X className="h-5 w-5" />
            </Button>
          </div>

          {/* Navigation */}
          <nav className="flex-1 overflow-y-auto p-4 space-y-1">
            {navigation.map((item) => (
              <div key={item.href}>
                <Link href={item.href}>
                  <a
                    className={cn(
                      "flex items-center gap-3 px-3 py-2 rounded-lg text-sm font-medium transition-colors",
                      isActive(item.href)
                        ? "bg-primary text-primary-foreground"
                        : "text-muted-foreground hover:bg-accent hover:text-accent-foreground"
                    )}
                  >
                    <item.icon className="h-5 w-5" />
                    {item.title}
                  </a>
                </Link>

                {/* Submenu */}
                {item.children && isActive(item.href) && (
                  <div className="ml-8 mt-1 space-y-1">
                    {item.children.map((child) => (
                      <Link key={child.href} href={child.href}>
                        <a
                          className={cn(
                            "flex items-center gap-2 px-3 py-1.5 rounded-md text-sm transition-colors",
                            isActive(child.href)
                              ? "bg-accent text-accent-foreground font-medium"
                              : "text-muted-foreground hover:bg-accent/50 hover:text-foreground"
                          )}
                        >
                          {child.title}
                        </a>
                      </Link>
                    ))}
                  </div>
                )}
              </div>
            ))}
          </nav>

          {/* Footer */}
          <div className="p-4 border-t border-border">
            <div className="text-xs text-muted-foreground">
              Platform Core v1.0
            </div>
          </div>
        </div>
      </aside>

      {/* Main content */}
      <div className="lg:pl-64">
        {/* Top header */}
        <header className="sticky top-0 z-30 flex items-center h-16 px-6 bg-card border-b border-border">
          <Button
            variant="ghost"
            size="icon"
            className="lg:hidden mr-2"
            onClick={() => setSidebarOpen(true)}
          >
            <Menu className="h-5 w-5" />
          </Button>

          <div className="flex-1" />

          {/* User info and logout */}
          <div className="flex items-center gap-4">
            {user && (
              <div className="text-sm">
                <div className="font-medium text-foreground">{user.fullName || user.username}</div>
                <div className="text-xs text-muted-foreground">{user.email}</div>
              </div>
            )}
            <Button
              variant="ghost"
              size="sm"
              onClick={handleLogout}
              className="text-muted-foreground hover:text-foreground"
            >
              <LogOut className="h-4 w-4 mr-2" />
              Logout
            </Button>
          </div>
        </header>

        {/* Page content */}
        <main className="p-6">
          {children}
        </main>
      </div>
    </div>
  );
}
