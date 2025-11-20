import { Toaster } from "@/components/ui/sonner";
import { TooltipProvider } from "@/components/ui/tooltip";
import NotFound from "@/pages/NotFound";
import { Route, Switch } from "wouter";
import ErrorBoundary from "./components/ErrorBoundary";
import { ThemeProvider } from "./contexts/ThemeContext";
import { AuthProvider } from "./contexts/AuthContext";
import ProtectedRoute from "./components/ProtectedRoute";
import Dashboard from "./pages/Home";
import ApiDefinitions from "./pages/uil/ApiDefinitions";
import IntegrationProfiles from "./pages/uil/IntegrationProfiles";
import Prompts from "./pages/ace/Prompts";
import Tools from "./pages/ace/Tools";
import Workflows from "./pages/ace/Workflows";
import WorkflowAssignments from "./pages/WorkflowAssignments";
import Users from "./pages/users/Users";
import Facilities from "./pages/users/Facilities";
import FacilitiesNew from "./pages/FacilitiesNew";
import Roles from "./pages/users/Roles";
import AuditLogs from "./pages/AuditLogs";
import Login from "./pages/Login";
import LLMProviders from "./pages/settings/LLMProviders";
import APIRegistry from "./pages/api-registry/APIRegistry";

function Router() {
  return (
    <Switch>
      <Route path="/login" component={Login} />
      <Route path="/">
        <ProtectedRoute>
          <Dashboard />
        </ProtectedRoute>
      </Route>
      <Route path="/uil/api-definitions">
        <ProtectedRoute>
          <ApiDefinitions />
        </ProtectedRoute>
      </Route>
      <Route path="/uil/integration-profiles">
        <ProtectedRoute>
          <IntegrationProfiles />
        </ProtectedRoute>
      </Route>
      <Route path="/ace/prompts">
        <ProtectedRoute>
          <Prompts />
        </ProtectedRoute>
      </Route>
      <Route path="/ace/tools">
        <ProtectedRoute>
          <Tools />
        </ProtectedRoute>
      </Route>
      <Route path="/ace/workflows">
        <ProtectedRoute>
          <Workflows />
        </ProtectedRoute>
      </Route>
      <Route path="/assignments">
        <ProtectedRoute>
          <WorkflowAssignments />
        </ProtectedRoute>
      </Route>
      <Route path="/users/list">
        <ProtectedRoute>
          <Users />
        </ProtectedRoute>
      </Route>
      <Route path="/facilities">
        <ProtectedRoute>
          <FacilitiesNew />
        </ProtectedRoute>
      </Route>
      <Route path="/facilities-old">
        <ProtectedRoute>
          <Facilities />
        </ProtectedRoute>
      </Route>
      <Route path="/roles">
        <ProtectedRoute>
          <Roles />
        </ProtectedRoute>
      </Route>
      <Route path="/audit-logs">
        <ProtectedRoute>
          <AuditLogs />
        </ProtectedRoute>
      </Route>
      <Route path="/settings/llm-providers">
        <ProtectedRoute>
          <LLMProviders />
        </ProtectedRoute>
      </Route>
      <Route path="/api-registry">
        <ProtectedRoute>
          <APIRegistry />
        </ProtectedRoute>
      </Route>
      <Route path={"/404"} component={NotFound} />
      <Route component={NotFound} />
    </Switch>
  );
}

function App() {
  return (
    <ErrorBoundary>
      <ThemeProvider defaultTheme="light">
        <AuthProvider>
          <TooltipProvider>
            <Toaster />
            <Router />
          </TooltipProvider>
        </AuthProvider>
      </ThemeProvider>
    </ErrorBoundary>
  );
}

export default App;
