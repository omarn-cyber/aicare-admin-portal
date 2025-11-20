import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Activity, Database, FileText, Users, TrendingUp, AlertCircle, CheckCircle2, Clock } from "lucide-react";
import LineChart from "@/components/charts/LineChart";
import BarChart from "@/components/charts/BarChart";
import PieChart from "@/components/charts/PieChart";
import MetricCard from "@/components/MetricCard";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { Button } from "@/components/ui/button";
import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import { Badge } from "@/components/ui/badge";

export default function Dashboard() {
  const [overview, setOverview] = useState<any>(null);
  const [workflowStats, setWorkflowStats] = useState<any>(null);
  const [llmUsage, setLlmUsage] = useState<any>(null);
  const [recentActivity, setRecentActivity] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [workflowTrend, setWorkflowTrend] = useState<any[]>([]);
  const [llmUsageTrend, setLlmUsageTrend] = useState<any[]>([]);
  const [providerDistribution, setProviderDistribution] = useState<any[]>([]);
  const [timeRange, setTimeRange] = useState<string>('7d');
  const [autoRefresh, setAutoRefresh] = useState(false);

  useEffect(() => {
    loadDashboardData();
  }, [timeRange]);
  
  useEffect(() => {
    if (!autoRefresh) return;
    const interval = setInterval(() => {
      loadDashboardData();
    }, 30000); // Refresh every 30 seconds
    return () => clearInterval(interval);
  }, [autoRefresh, timeRange]);

  const generateMockWorkflowTrend = () => {
    const days = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
    return days.map(day => ({
      day,
      completed: Math.floor(Math.random() * 50) + 20,
      failed: Math.floor(Math.random() * 10),
      running: Math.floor(Math.random() * 15) + 5,
    }));
  };

  const generateMockLlmUsageTrend = () => {
    const days = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
    return days.map(day => ({
      day,
      tokens: Math.floor(Math.random() * 50000) + 10000,
      cost: (Math.random() * 50 + 10).toFixed(2),
    }));
  };

  const generateMockProviderDistribution = () => [
    { name: 'OpenAI', value: 45 },
    { name: 'Gemini', value: 25 },
    { name: 'Claude', value: 20 },
    { name: 'Azure', value: 10 },
  ];

  const loadDashboardData = async () => {
    try {
      const [overviewRes, workflowRes, llmRes, activityRes] = await Promise.all([
        api.dashboard.getOverview(),
        api.dashboard.getWorkflowExecutions(),
        api.dashboard.getLlmUsage(),
        api.dashboard.getRecentActivity(10),
      ]);
      setOverview(overviewRes.data);
      setWorkflowStats(workflowRes.data);
      setLlmUsage(llmRes.data);
      setRecentActivity(activityRes.data);
      
      // Generate mock trend data for visualization (replace with real API data later)
      setWorkflowTrend(generateMockWorkflowTrend());
      setLlmUsageTrend(generateMockLlmUsageTrend());
      setProviderDistribution(generateMockProviderDistribution());
    } catch (error) {
      console.error('Failed to load dashboard data:', error);
    } finally {
      setLoading(false);
    }
  };

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold text-foreground">Platform Overview</h1>
            <p className="text-muted-foreground mt-1">
            Monitor and manage your AI-Care Platform Core
          </p>
          </div>
          <div className="flex items-center gap-4">
            <Select value={timeRange} onValueChange={setTimeRange}>
              <SelectTrigger className="w-[180px]">
                <SelectValue placeholder="Select time range" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="24h">Last 24 hours</SelectItem>
                <SelectItem value="7d">Last 7 days</SelectItem>
                <SelectItem value="30d">Last 30 days</SelectItem>
                <SelectItem value="90d">Last 90 days</SelectItem>
              </SelectContent>
            </Select>
            <Button
              variant={autoRefresh ? "default" : "outline"}
              size="sm"
              onClick={() => setAutoRefresh(!autoRefresh)}
            >
              <Activity className="h-4 w-4 mr-2" />
              {autoRefresh ? "Auto-refresh ON" : "Auto-refresh OFF"}
            </Button>
          </div>
        </div>

        {loading ? (
          <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
            {[...Array(4)].map((_, i) => (
              <Card key={i}>
                <CardHeader className="animate-pulse">
                  <div className="h-4 bg-muted rounded w-20" />
                  <div className="h-8 bg-muted rounded w-16 mt-2" />
                </CardHeader>
              </Card>
            ))}
          </div>
        ) : (
          <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
            <MetricCard
              title="Total Facilities"
              value={overview?.facilities || 0}
              description="Active healthcare facilities"
              icon={Database}
              trend={{ value: 12, isPositive: true }}
            />
            <MetricCard
              title="Active Users"
              value={overview?.users || 0}
              description="Registered platform users"
              icon={Users}
              trend={{ value: 8, isPositive: true }}
            />
            <MetricCard
              title="Workflows"
              value={overview?.workflows || 0}
              description="Total workflow definitions"
              icon={Activity}
              trend={{ value: 5, isPositive: true }}
            />
            <MetricCard
              title="API Calls"
              value={overview?.apiCalls ? overview.apiCalls.toLocaleString() : 0}
              description={`In the last ${timeRange === '24h' ? '24 hours' : timeRange === '7d' ? '7 days' : timeRange === '30d' ? '30 days' : '90 days'}`}
              icon={TrendingUp}
              trend={{ value: 23, isPositive: true }}
            />
          </div>
        )}

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          <Card>
            <CardHeader>
              <CardTitle>Workflow Executions</CardTitle>
              <CardDescription>Last 30 days</CardDescription>
            </CardHeader>
            <CardContent>
              {loading ? (
                <div className="space-y-2">
                  <div className="h-4 bg-muted rounded animate-pulse" />
                  <div className="h-4 bg-muted rounded animate-pulse" />
                </div>
              ) : (
                <div className="space-y-3">
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-muted-foreground">Total</span>
                    <span className="text-2xl font-bold">{workflowStats?.total || 0}</span>
                  </div>
                  <div className="space-y-1">
                    <div className="flex items-center justify-between text-sm">
                      <span className="flex items-center gap-1">
                        <CheckCircle2 className="h-3 w-3 text-green-600" />
                        Completed
                      </span>
                      <span className="font-medium">{workflowStats?.completed || 0}</span>
                    </div>
                    <div className="flex items-center justify-between text-sm">
                      <span className="flex items-center gap-1">
                        <AlertCircle className="h-3 w-3 text-red-600" />
                        Failed
                      </span>
                      <span className="font-medium">{workflowStats?.failed || 0}</span>
                    </div>
                    <div className="flex items-center justify-between text-sm">
                      <span className="flex items-center gap-1">
                        <Clock className="h-3 w-3 text-blue-600" />
                        Running
                      </span>
                      <span className="font-medium">{workflowStats?.running || 0}</span>
                    </div>
                  </div>
                </div>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>LLM Usage</CardTitle>
              <CardDescription>Token consumption</CardDescription>
            </CardHeader>
            <CardContent>
              {loading ? (
                <div className="space-y-2">
                  <div className="h-4 bg-muted rounded animate-pulse" />
                  <div className="h-4 bg-muted rounded animate-pulse" />
                </div>
              ) : (
                <div className="space-y-3">
                  <div className="flex items-center justify-between">
                    <span className="text-sm text-muted-foreground">Total Calls</span>
                    <span className="text-2xl font-bold">{llmUsage?.totalCalls?.toLocaleString() || 0}</span>
                  </div>
                  <div className="space-y-1">
                    <div className="flex items-center justify-between text-sm">
                      <span className="text-muted-foreground">Tokens</span>
                      <span className="font-medium">{llmUsage?.totalTokens?.toLocaleString() || 0}</span>
                    </div>
                    <div className="flex items-center justify-between text-sm">
                      <span className="text-muted-foreground">Cost</span>
                      <span className="font-medium">${llmUsage?.totalCost?.toFixed(2) || '0.00'}</span>
                    </div>
                  </div>
                </div>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>Platform Health</CardTitle>
              <CardDescription>System status</CardDescription>
            </CardHeader>
            <CardContent>
              <div className="space-y-2">
                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">Database</span>
                  <Badge variant="outline" className="bg-green-50 text-green-700 border-green-200">
                    Operational
                  </Badge>
                </div>
                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">UIL Service</span>
                  <Badge variant="outline" className="bg-green-50 text-green-700 border-green-200">
                    Operational
                  </Badge>
                </div>
                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">Flow Orchestrator</span>
                  <Badge variant="outline" className="bg-green-50 text-green-700 border-green-200">
                    Operational
                  </Badge>
                </div>
                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">COP</span>
                  <Badge variant="outline" className="bg-green-50 text-green-700 border-green-200">
                    Operational
                  </Badge>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Workflow Execution Trends</CardTitle>
              <CardDescription>Daily workflow status over the last week</CardDescription>
            </CardHeader>
            <CardContent>
              {loading ? (
                <div className="h-[300px] flex items-center justify-center">
                  <div className="animate-pulse text-muted-foreground">Loading chart...</div>
                </div>
              ) : (
                <BarChart
                  data={workflowTrend}
                  xKey="day"
                  bars={[
                    { key: 'completed', color: '#10b981', name: 'Completed' },
                    { key: 'failed', color: '#ef4444', name: 'Failed' },
                    { key: 'running', color: '#3b82f6', name: 'Running' },
                  ]}
                  height={300}
                />
              )}
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>LLM Usage Trends</CardTitle>
              <CardDescription>Token consumption over the last week</CardDescription>
            </CardHeader>
            <CardContent>
              {loading ? (
                <div className="h-[300px] flex items-center justify-center">
                  <div className="animate-pulse text-muted-foreground">Loading chart...</div>
                </div>
              ) : (
                <LineChart
                  data={llmUsageTrend}
                  xKey="day"
                  lines={[
                    { key: 'tokens', color: '#6366f1', name: 'Tokens' },
                  ]}
                  height={300}
                />
              )}
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Recent Activity</CardTitle>
              <CardDescription>Latest system events</CardDescription>
            </CardHeader>
            <CardContent>
              {loading ? (
                <div className="space-y-2">
                  {[...Array(5)].map((_, i) => (
                    <div key={i} className="h-12 bg-muted rounded animate-pulse" />
                  ))}
                </div>
              ) : recentActivity.length > 0 ? (
                <div className="space-y-3">
                  {recentActivity.map((log: any) => (
                    <div key={log.auditId} className="flex items-start gap-3 pb-3 border-b last:border-0 last:pb-0">
                      <Activity className="h-4 w-4 text-muted-foreground mt-0.5" />
                      <div className="flex-1 min-w-0">
                        <p className="text-sm font-medium truncate">{log.actionType}</p>
                        <p className="text-xs text-muted-foreground">
                          {log.entityType} • {new Date(log.timestamp).toLocaleString()}
                        </p>
                      </div>
                      <Badge variant={log.status === 'Success' ? 'default' : 'destructive'} className="text-xs">
                        {log.status}
                      </Badge>
                    </div>
                  ))}
                </div>
              ) : (
                <p className="text-sm text-muted-foreground text-center py-4">No recent activity</p>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>LLM Provider Distribution</CardTitle>
              <CardDescription>Usage by provider</CardDescription>
            </CardHeader>
            <CardContent>
              {loading ? (
                <div className="h-[300px] flex items-center justify-center">
                  <div className="animate-pulse text-muted-foreground">Loading chart...</div>
                </div>
              ) : (
                <PieChart
                  data={providerDistribution}
                  colors={['#3b82f6', '#10b981', '#f59e0b', '#ef4444']}
                  height={300}
                />
              )}
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Platform Components</CardTitle>
              <CardDescription>Registry statistics</CardDescription>
            </CardHeader>
            <CardContent>
              <div className="space-y-3">
                <div className="flex items-center justify-between p-3 bg-accent/50 rounded-lg">
                  <div className="flex items-center gap-2">
                    <Database className="h-4 w-4 text-primary" />
                    <span className="text-sm font-medium">API Definitions</span>
                  </div>
                  <span className="text-lg font-bold">{overview?.apiDefinitions || 0}</span>
                </div>
                <div className="flex items-center justify-between p-3 bg-accent/50 rounded-lg">
                  <div className="flex items-center gap-2">
                    <FileText className="h-4 w-4 text-primary" />
                    <span className="text-sm font-medium">Prompts</span>
                  </div>
                  <span className="text-lg font-bold">{overview?.prompts || 0}</span>
                </div>
                <div className="flex items-center justify-between p-3 bg-accent/50 rounded-lg">
                  <div className="flex items-center gap-2">
                    <Activity className="h-4 w-4 text-primary" />
                    <span className="text-sm font-medium">Workflows</span>
                  </div>
                  <span className="text-lg font-bold">{overview?.workflows || 0}</span>
                </div>
                <div className="flex items-center justify-between p-3 bg-accent/50 rounded-lg">
                  <div className="flex items-center gap-2">
                    <TrendingUp className="h-4 w-4 text-primary" />
                    <span className="text-sm font-medium">Integration Profiles</span>
                  </div>
                  <span className="text-lg font-bold">{overview?.integrationProfiles || 0}</span>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>
    </DashboardLayout>
  );
}
