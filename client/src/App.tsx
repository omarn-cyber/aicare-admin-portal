import { Toaster } from "@/components/ui/sonner";
import { TooltipProvider } from "@/components/ui/tooltip";
import NotFound from "@/pages/NotFound";
import { Route, Switch } from "wouter";
import ErrorBoundary from "./components/ErrorBoundary";
import { ThemeProvider } from "./contexts/ThemeContext";
import Dashboard from "./pages/Home";
import ApiDefinitions from "./pages/uil/ApiDefinitions";
import IntegrationProfiles from "./pages/uil/IntegrationProfiles";
import Prompts from "./pages/ace/Prompts";
import Tools from "./pages/ace/Tools";
import Workflows from "./pages/ace/Workflows";
import WorkflowAssignments from "./pages/WorkflowAssignments";
import Users from "./pages/users/Users";
import Facilities from "./pages/users/Facilities";
import Roles from "./pages/users/Roles";
import AuditLogs from "./pages/AuditLogs";

function Router() {
  return (
    <Switch>
      <Route path={"/"} component={Dashboard} />
      <Route path={"/uil/api-definitions"} component={ApiDefinitions} />
      <Route path={"/uil/integration-profiles"} component={IntegrationProfiles} />
      <Route path={"/ace/prompts"} component={Prompts} />
      <Route path={"/ace/tools"} component={Tools} />
      <Route path={"/ace/workflows"} component={Workflows} />
      <Route path={"/assignments"} component={WorkflowAssignments} />
      <Route path={"/users/list"} component={Users} />
      <Route path={"/facilities"} component={Facilities} />
      <Route path={"/roles"} component={Roles} />
      <Route path={"/audit-logs"} component={AuditLogs} />
      <Route path={"/404"} component={NotFound} />
      <Route component={NotFound} />
    </Switch>
  );
}

function App() {
  return (
    <ErrorBoundary>
      <ThemeProvider defaultTheme="light">
        <TooltipProvider>
          <Toaster />
          <Router />
        </TooltipProvider>
      </ThemeProvider>
    </ErrorBoundary>
  );
}

export default App;
