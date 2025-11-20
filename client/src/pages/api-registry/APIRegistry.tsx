import { useState, useEffect } from "react";
import { uilConnectorApi, UILConnector } from "@/lib/api-client";
import { toast } from "sonner";
import DashboardLayout from "@/components/DashboardLayout";
import AddExternalAPIDialog from "@/components/AddExternalAPIDialog";
// Tabs removed - using custom implementation
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import {
  Search,
  Plus,
  TestTube,
  CheckCircle2,
  XCircle,
  AlertCircle,
  ExternalLink,
  Code,
  Database,
} from "lucide-react";

// Mock data for Internal APIs (would come from Swagger JSON)
const internalAPIs = [
  {
    id: 1,
    path: "/api/users",
    method: "GET",
    description: "Get all users",
    controller: "UsersController",
    requiresAuth: true,
    roles: ["Admin", "FacilityAdmin"],
  },
  {
    id: 2,
    path: "/api/users/{id}",
    method: "GET",
    description: "Get user by ID",
    controller: "UsersController",
    requiresAuth: true,
    roles: ["Admin", "FacilityAdmin"],
  },
  {
    id: 3,
    path: "/api/tools",
    method: "GET",
    description: "Get all tools",
    controller: "ToolsController",
    requiresAuth: false,
    roles: [],
  },
  {
    id: 4,
    path: "/api/workflows",
    method: "GET",
    description: "Get all workflows",
    controller: "WorkflowsController",
    requiresAuth: false,
    roles: [],
  },
  {
    id: 5,
    path: "/api/prompts",
    method: "GET",
    description: "Get all prompts",
    controller: "PromptsController",
    requiresAuth: false,
    roles: [],
  },
];



const getMethodBadgeColor = (method: string) => {
  const colors: Record<string, string> = {
    GET: "bg-blue-500",
    POST: "bg-green-500",
    PUT: "bg-yellow-500",
    DELETE: "bg-red-500",
    PATCH: "bg-purple-500",
  };
  return colors[method] || "bg-gray-500";
};

const getStatusBadgeColor = (status: string) => {
  const colors: Record<string, string> = {
    Draft: "bg-gray-500",
    Testing: "bg-blue-500",
    Active: "bg-green-500",
    Deprecated: "bg-red-500",
  };
  return colors[status] || "bg-gray-500";
};

const getCompletenessColor = (percentage: number) => {
  if (percentage >= 80) return "text-green-600";
  if (percentage >= 50) return "text-yellow-600";
  return "text-red-600";
};

export default function APIRegistry() {
  const [searchTerm, setSearchTerm] = useState("");
  const [activeTab, setActiveTab] = useState("internal");
  const [externalAPIs, setExternalAPIs] = useState<UILConnector[]>([]);
  const [isLoading, setIsLoading] = useState(true);

  // Load connectors function
  const loadConnectors = async () => {
    try {
      setIsLoading(true);
      const connectors = await uilConnectorApi.getAll();
      setExternalAPIs(connectors);
    } catch (error) {
      console.error('Failed to fetch UIL connectors:', error);
      toast.error('Failed to load external APIs');
    } finally {
      setIsLoading(false);
    }
  };

  // Fetch UIL Connectors from backend
  useEffect(() => {
    loadConnectors();
  }, []);

  const handleTestConnection = async (id: number) => {
    try {
      toast.info('Testing connection...');
      const result = await uilConnectorApi.testConnection(id);
      if (result.success) {
        toast.success('Connection test successful!');
        // Refresh the list to show updated status
        const connectors = await uilConnectorApi.getAll();
        setExternalAPIs(connectors);
      } else {
        toast.error(`Connection test failed: ${result.message}`);
      }
    } catch (error: any) {
      console.error('Connection test error:', error);
      toast.error(error.response?.data?.error || 'Connection test failed');
    }
  };

  const filteredInternalAPIs = internalAPIs.filter(
    (api) =>
      api.path.toLowerCase().includes(searchTerm.toLowerCase()) ||
      api.description.toLowerCase().includes(searchTerm.toLowerCase()) ||
      api.controller.toLowerCase().includes(searchTerm.toLowerCase())
  );

  const filteredExternalAPIs = externalAPIs.filter(
    (api) =>
      api.name.toLowerCase().includes(searchTerm.toLowerCase()) ||
      api.provider.toLowerCase().includes(searchTerm.toLowerCase()) ||
      api.apiType.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <DashboardLayout>
      <div className="space-y-6">
        {/* Header */}
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold tracking-tight">API Registry</h1>
            <p className="text-muted-foreground mt-2">
              Centralized governance for all platform APIs - internal and external
            </p>
          </div>
          <AddExternalAPIDialog onSuccess={loadConnectors} />
        </div>

        {/* Stats Cards */}
        <div className="grid gap-4 md:grid-cols-4">
          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">Internal APIs</CardTitle>
              <Code className="h-4 w-4 text-muted-foreground" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">{internalAPIs.length}</div>
              <p className="text-xs text-muted-foreground">Auto-discovered from Swagger</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">External APIs</CardTitle>
              <ExternalLink className="h-4 w-4 text-muted-foreground" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">{externalAPIs.length}</div>
              <p className="text-xs text-muted-foreground">Registered UIL connectors</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">Active Connectors</CardTitle>
              <CheckCircle2 className="h-4 w-4 text-green-600" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">
                {externalAPIs.filter((api) => api.isActive).length}
              </div>
              <p className="text-xs text-muted-foreground">Ready for production use</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
              <CardTitle className="text-sm font-medium">Avg Completeness</CardTitle>
              <Database className="h-4 w-4 text-muted-foreground" />
            </CardHeader>
            <CardContent>
              <div className="text-2xl font-bold">
                {Math.round(
                  externalAPIs.reduce((sum, api) => sum + api.completenessPercentage, 0) /
                    externalAPIs.length
                )}
                %
              </div>
              <p className="text-xs text-muted-foreground">Documentation quality</p>
            </CardContent>
          </Card>
        </div>

        {/* Search Bar */}
        <div className="flex items-center gap-4">
          <div className="relative flex-1">
            <Search className="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
            <Input
              placeholder="Search APIs by name, path, provider, or type..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="pl-10"
            />
          </div>
        </div>

        {/* Custom Tabs */}
        <div className="space-y-4">
          <div className="inline-flex h-9 items-center justify-center rounded-lg bg-muted p-1 text-muted-foreground">
            <button
              onClick={() => setActiveTab("internal")}
              className={`inline-flex items-center justify-center whitespace-nowrap rounded-md px-3 py-1 text-sm font-medium ring-offset-background transition-all focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:pointer-events-none disabled:opacity-50 ${
                activeTab === "internal"
                  ? "bg-background text-foreground shadow"
                  : "hover:bg-background/50"
              }`}
            >
              Internal APIs ({filteredInternalAPIs.length})
            </button>
            <button
              onClick={() => setActiveTab("external")}
              className={`inline-flex items-center justify-center whitespace-nowrap rounded-md px-3 py-1 text-sm font-medium ring-offset-background transition-all focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 disabled:pointer-events-none disabled:opacity-50 ${
                activeTab === "external"
                  ? "bg-background text-foreground shadow"
                  : "hover:bg-background/50"
              }`}
            >
              External APIs ({filteredExternalAPIs.length})
            </button>
          </div>

          {/* Internal APIs Tab */}
          {activeTab === "internal" && (
            <Card>
              <CardHeader>
                <CardTitle>Internal Platform APIs</CardTitle>
                <CardDescription>
                  Auto-discovered from Swagger - all backend controllers and endpoints
                </CardDescription>
              </CardHeader>
              <CardContent>
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Method</TableHead>
                      <TableHead>Path</TableHead>
                      <TableHead>Description</TableHead>
                      <TableHead>Controller</TableHead>
                      <TableHead>Auth Required</TableHead>
                      <TableHead>Roles</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {filteredInternalAPIs.map((api) => (
                      <TableRow key={api.id}>
                        <TableCell>
                          <Badge className={`${getMethodBadgeColor(api.method)} text-white`}>
                            {api.method}
                          </Badge>
                        </TableCell>
                        <TableCell className="font-mono text-sm">{api.path}</TableCell>
                        <TableCell>{api.description}</TableCell>
                        <TableCell className="text-sm text-muted-foreground">
                          {api.controller}
                        </TableCell>
                        <TableCell>
                          {api.requiresAuth ? (
                            <CheckCircle2 className="h-4 w-4 text-green-600" />
                          ) : (
                            <XCircle className="h-4 w-4 text-gray-400" />
                          )}
                        </TableCell>
                        <TableCell>
                          <div className="flex gap-1">
                            {api.roles.map((role) => (
                              <Badge key={role} variant="outline" className="text-xs">
                                {role}
                              </Badge>
                            ))}
                          </div>
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </CardContent>
            </Card>
          )}

          {/* External APIs Tab */}
          {activeTab === "external" && (
            <Card>
              <CardHeader>
                <CardTitle>External API Connectors (UIL)</CardTitle>
                <CardDescription>
                  Registered external APIs with AI-assisted documentation and validation
                </CardDescription>
              </CardHeader>
              <CardContent>
                <Table>
                  <TableHeader>
                    <TableRow>
                      <TableHead>Name</TableHead>
                      <TableHead>Type</TableHead>
                      <TableHead>Provider</TableHead>
                      <TableHead>Base URL</TableHead>
                      <TableHead>Status</TableHead>
                      <TableHead>Completeness</TableHead>
                      <TableHead>Connection</TableHead>
                      <TableHead>Actions</TableHead>
                    </TableRow>
                  </TableHeader>
                  <TableBody>
                    {isLoading ? (
                      <TableRow>
                        <TableCell colSpan={8} className="text-center py-8 text-muted-foreground">
                          Loading external APIs...
                        </TableCell>
                      </TableRow>
                    ) : filteredExternalAPIs.length === 0 ? (
                      <TableRow>
                        <TableCell colSpan={8} className="text-center py-8 text-muted-foreground">
                          No external APIs found
                        </TableCell>
                      </TableRow>
                    ) : filteredExternalAPIs.map((api) => (
                      <TableRow key={api.id}>
                        <TableCell className="font-medium">{api.name}</TableCell>
                        <TableCell>
                          <Badge variant="outline">{api.apiType}</Badge>
                        </TableCell>
                        <TableCell className="text-sm text-muted-foreground">
                          {api.provider || 'N/A'}
                        </TableCell>
                        <TableCell className="font-mono text-xs max-w-xs truncate">
                          {api.baseUrl}
                        </TableCell>
                        <TableCell>
                          <Badge className={`${getStatusBadgeColor(api.status)} text-white`}>
                            {api.status}
                          </Badge>
                        </TableCell>
                        <TableCell>
                          <div className="flex items-center gap-2">
                            <span
                              className={`font-semibold ${getCompletenessColor(
                                api.completenessPercentage
                              )}`}
                            >
                              {api.completenessPercentage}%
                            </span>
                            {api.completenessPercentage < 100 && (
                              <AlertCircle className="h-4 w-4 text-yellow-600" />
                            )}
                          </div>
                        </TableCell>
                        <TableCell>
                          {api.connectionTestPassed ? (
                            <CheckCircle2 className="h-4 w-4 text-green-600" />
                          ) : (
                            <XCircle className="h-4 w-4 text-red-600" />
                          )}
                        </TableCell>
                        <TableCell>
                          <div className="flex gap-2">
                            <Button 
                              size="sm" 
                              variant="outline"
                              onClick={() => handleTestConnection(api.id)}
                            >
                              <TestTube className="h-3 w-3 mr-1" />
                              Test
                            </Button>
                            <Button size="sm" variant="outline">
                              Edit
                            </Button>
                          </div>
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </CardContent>
            </Card>
          )}
        </div>
      </div>
    </DashboardLayout>
  );
}
