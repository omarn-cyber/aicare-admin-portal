import DashboardLayout from "@/components/DashboardLayout";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import ConfirmDialog from "@/components/ConfirmDialog";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { useEffect, useState } from "react";
import { api } from "@/lib/api";
import { Plus, Pencil, Trash2, Brain, Check, X } from "lucide-react";
import { toast } from "sonner";
import LoadingSkeleton from "@/components/LoadingSkeleton";
import EmptyState from "@/components/EmptyState";
import { Badge } from "@/components/ui/badge";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";

interface LLMProvider {
  credentialId: string;
  providerType: string;
  credentialLevel: 'Global' | 'Facility' | 'User';
  facilityId?: number;
  userId?: number;
  apiKey: string;
  model?: string;
  temperature?: number;
  maxTokens?: number;
  isActive: boolean;
}

const PROVIDER_TYPES = [
  { value: 'OpenAI', label: 'OpenAI (GPT-4, GPT-3.5)' },
  { value: 'Gemini', label: 'Google Gemini' },
  { value: 'Claude', label: 'Anthropic Claude' },
  { value: 'AzureOpenAI', label: 'Azure OpenAI' },
];

const MODELS_BY_PROVIDER: Record<string, string[]> = {
  OpenAI: ['gpt-4', 'gpt-4-turbo', 'gpt-3.5-turbo'],
  Gemini: ['gemini-pro', 'gemini-pro-vision'],
  Claude: ['claude-3-opus', 'claude-3-sonnet', 'claude-3-haiku'],
  AzureOpenAI: ['gpt-4', 'gpt-35-turbo'],
};

export default function LLMProviders() {
  const [data, setData] = useState<LLMProvider[]>([]);
  const [loading, setLoading] = useState(true);
  const [dialogOpen, setDialogOpen] = useState(false);
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false);
  const [editingProvider, setEditingProvider] = useState<LLMProvider | null>(null);
  const [deletingProvider, setDeletingProvider] = useState<LLMProvider | null>(null);
  const [activeTab, setActiveTab] = useState<'Global' | 'Facility' | 'User'>('Global');
  const [formData, setFormData] = useState({
    providerType: 'OpenAI',
    credentialLevel: 'Global' as 'Global' | 'Facility' | 'User',
    facilityId: '',
    userId: '',
    apiKey: '',
    model: 'gpt-4',
    temperature: 0.7,
    maxTokens: 2000,
    isActive: true,
  });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      const response = await api.llmProviders.getAll();
      setData(response.data);
    } catch (error) {
      console.error("Failed to load LLM providers:", error);
      toast.error("Failed to load LLM providers");
    } finally {
      setLoading(false);
    }
  };

  const handleAdd = () => {
    setEditingProvider(null);
    setFormData({
      providerType: 'OpenAI',
      credentialLevel: activeTab,
      facilityId: '',
      userId: '',
      apiKey: '',
      model: 'gpt-4',
      temperature: 0.7,
      maxTokens: 2000,
      isActive: true,
    });
    setDialogOpen(true);
  };

  const handleEdit = (provider: LLMProvider) => {
    setEditingProvider(provider);
    setFormData({
      providerType: provider.providerType,
      credentialLevel: provider.credentialLevel,
      facilityId: provider.facilityId?.toString() || '',
      userId: provider.userId?.toString() || '',
      apiKey: provider.apiKey,
      model: provider.model || 'gpt-4',
      temperature: provider.temperature || 0.7,
      maxTokens: provider.maxTokens || 2000,
      isActive: provider.isActive,
    });
    setDialogOpen(true);
  };

  const handleDelete = (provider: LLMProvider) => {
    setDeletingProvider(provider);
    setDeleteDialogOpen(true);
  };

  const handleSubmit = async () => {
    try {
      const payload = {
        providerType: formData.providerType,
        credentialLevel: formData.credentialLevel,
        facilityId: formData.facilityId ? parseInt(formData.facilityId) : undefined,
        userId: formData.userId ? parseInt(formData.userId) : undefined,
        apiKey: formData.apiKey,
        model: formData.model,
        temperature: formData.temperature,
        maxTokens: formData.maxTokens,
        isActive: formData.isActive,
      };

      if (editingProvider) {
        await api.llmProviders.update(editingProvider.credentialId, payload);
        toast.success("Provider updated successfully");
      } else {
        await api.llmProviders.create(payload);
        toast.success("Provider added successfully");
      }

      setDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Failed to save provider:", error);
      toast.error("Failed to save provider");
    }
  };

  const confirmDelete = async () => {
    if (!deletingProvider) return;

    try {
      await api.llmProviders.delete(deletingProvider.credentialId);
      toast.success("Provider deleted successfully");
      setDeleteDialogOpen(false);
      loadData();
    } catch (error) {
      console.error("Failed to delete provider:", error);
      toast.error("Failed to delete provider");
    }
  };

  const filteredData = data.filter(p => p.credentialLevel === activeTab);

  return (
    <DashboardLayout>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <div>
            <h1 className="text-3xl font-bold">LLM Provider Configuration</h1>
            <p className="text-muted-foreground mt-1">
              Manage AI provider credentials and settings (3-tier: Global/Facility/User)
            </p>
          </div>
        </div>

        <Tabs value={activeTab} onValueChange={(v) => setActiveTab(v as any)}>
          <TabsList>
            <TabsTrigger value="Global">Global</TabsTrigger>
            <TabsTrigger value="Facility">Facility</TabsTrigger>
            <TabsTrigger value="User">User</TabsTrigger>
          </TabsList>

          <TabsContent value={activeTab} className="mt-6">
            <Card>
              <CardHeader>
                <div className="flex items-center justify-between">
                  <div>
                    <CardTitle>{activeTab} Level Credentials</CardTitle>
                    <CardDescription>
                      {activeTab === 'Global' && 'Platform-wide default credentials used when facility/user credentials are not set'}
                      {activeTab === 'Facility' && 'Facility-specific credentials that override global defaults'}
                      {activeTab === 'User' && 'User-specific credentials that override facility and global defaults'}
                    </CardDescription>
                  </div>
                  <Button onClick={handleAdd}>
                    <Plus className="h-4 w-4 mr-2" />
                    Add {activeTab} Credential
                  </Button>
                </div>
              </CardHeader>
              <CardContent>
                {loading ? (
                  <LoadingSkeleton rows={5} />
                ) : filteredData.length === 0 ? (
                  <EmptyState
                    icon={Brain}
                    title={`No ${activeTab.toLowerCase()} credentials found`}
                    description={`Add ${activeTab.toLowerCase()} level credentials to configure LLM providers`}
                    action={
                      <Button onClick={handleAdd}>
                        <Plus className="h-4 w-4 mr-2" />
                        Add Credential
                      </Button>
                    }
                  />
                ) : (
                  <Table>
                    <TableHeader>
                      <TableRow>
                        <TableHead>Provider</TableHead>
                        <TableHead>Model</TableHead>
                        {activeTab === 'Facility' && <TableHead>Facility ID</TableHead>}
                        {activeTab === 'User' && <TableHead>User ID</TableHead>}
                        <TableHead>Temperature</TableHead>
                        <TableHead>Max Tokens</TableHead>
                        <TableHead>Status</TableHead>
                        <TableHead className="text-right">Actions</TableHead>
                      </TableRow>
                    </TableHeader>
                    <TableBody>
                      {filteredData.map((item) => (
                        <TableRow key={item.credentialId}>
                          <TableCell className="font-medium">{item.providerType}</TableCell>
                          <TableCell className="text-muted-foreground">{item.model}</TableCell>
                          {activeTab === 'Facility' && <TableCell>{item.facilityId}</TableCell>}
                          {activeTab === 'User' && <TableCell>{item.userId}</TableCell>}
                          <TableCell>{item.temperature}</TableCell>
                          <TableCell>{item.maxTokens}</TableCell>
                          <TableCell>
                            <Badge variant={item.isActive ? "default" : "secondary"}>
                              {item.isActive ? (
                                <><Check className="h-3 w-3 mr-1" /> Active</>
                              ) : (
                                <><X className="h-3 w-3 mr-1" /> Inactive</>
                              )}
                            </Badge>
                          </TableCell>
                          <TableCell className="text-right">
                            <div className="flex justify-end gap-2">
                              <Button
                                variant="ghost"
                                size="icon"
                                onClick={() => handleEdit(item)}
                              >
                                <Pencil className="h-4 w-4" />
                              </Button>
                              <Button
                                variant="ghost"
                                size="icon"
                                onClick={() => handleDelete(item)}
                              >
                                <Trash2 className="h-4 w-4 text-destructive" />
                              </Button>
                            </div>
                          </TableCell>
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                )}
              </CardContent>
            </Card>
          </TabsContent>
        </Tabs>
      </div>

      {/* Add/Edit Dialog */}
      <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
        <DialogContent className="max-w-2xl">
          <DialogHeader>
            <DialogTitle>
              {editingProvider ? "Edit" : "Add"} {formData.credentialLevel} LLM Credential
            </DialogTitle>
            <DialogDescription>
              Configure LLM provider credentials and model settings
            </DialogDescription>
          </DialogHeader>
          <div className="grid gap-4 py-4">
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="providerType">Provider Type</Label>
                <Select
                  value={formData.providerType}
                  onValueChange={(value) => {
                    setFormData({ ...formData, providerType: value, model: MODELS_BY_PROVIDER[value][0] });
                  }}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {PROVIDER_TYPES.map((provider) => (
                      <SelectItem key={provider.value} value={provider.value}>
                        {provider.label}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>

              <div className="space-y-2">
                <Label htmlFor="model">Model</Label>
                <Select
                  value={formData.model}
                  onValueChange={(value) => setFormData({ ...formData, model: value })}
                >
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    {MODELS_BY_PROVIDER[formData.providerType]?.map((model) => (
                      <SelectItem key={model} value={model}>
                        {model}
                      </SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
            </div>

            {formData.credentialLevel === 'Facility' && (
              <div className="space-y-2">
                <Label htmlFor="facilityId">Facility ID</Label>
                <Input
                  id="facilityId"
                  type="number"
                  value={formData.facilityId}
                  onChange={(e) => setFormData({ ...formData, facilityId: e.target.value })}
                />
              </div>
            )}

            {formData.credentialLevel === 'User' && (
              <div className="space-y-2">
                <Label htmlFor="userId">User ID</Label>
                <Input
                  id="userId"
                  type="number"
                  value={formData.userId}
                  onChange={(e) => setFormData({ ...formData, userId: e.target.value })}
                />
              </div>
            )}

            <div className="space-y-2">
              <Label htmlFor="apiKey">API Key</Label>
              <Input
                id="apiKey"
                type="password"
                placeholder="sk-..."
                value={formData.apiKey}
                onChange={(e) => setFormData({ ...formData, apiKey: e.target.value })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="temperature">Temperature</Label>
                <Input
                  id="temperature"
                  type="number"
                  step="0.1"
                  min="0"
                  max="2"
                  value={formData.temperature}
                  onChange={(e) => setFormData({ ...formData, temperature: parseFloat(e.target.value) })}
                />
              </div>

              <div className="space-y-2">
                <Label htmlFor="maxTokens">Max Tokens</Label>
                <Input
                  id="maxTokens"
                  type="number"
                  value={formData.maxTokens}
                  onChange={(e) => setFormData({ ...formData, maxTokens: parseInt(e.target.value) })}
                />
              </div>
            </div>
          </div>
          <DialogFooter>
            <Button variant="outline" onClick={() => setDialogOpen(false)}>
              Cancel
            </Button>
            <Button onClick={handleSubmit} disabled={!formData.apiKey.trim()}>
              {editingProvider ? "Update" : "Create"}
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      <ConfirmDialog
        open={deleteDialogOpen}
        onOpenChange={setDeleteDialogOpen}
        title="Delete LLM Credential"
        description={`Are you sure you want to delete this ${deletingProvider?.credentialLevel} credential for ${deletingProvider?.providerType}? This action cannot be undone.`}
        onConfirm={confirmDelete}
      />
    </DashboardLayout>
  );
}
