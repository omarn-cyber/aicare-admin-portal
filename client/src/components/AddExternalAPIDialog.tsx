import { useState } from "react";
import { uilConnectorApi } from "@/lib/api-client";
import { toast } from "sonner";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogTitle,
  DialogTrigger,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Badge } from "@/components/ui/badge";
import { Plus, Trash2, Upload } from "lucide-react";
import CustomParameterInput, { CustomParameter } from "@/components/CustomParameterInput";

interface Endpoint {
  path: string;
  method: string;
  description: string;
}

interface FormData {
  name: string;
  description: string;
  apiType: string;
  provider: string;
  baseUrl: string;
  authType: string;
  apiKey: string;
  rateLimitPerHour: number;
  timeoutSeconds: number;
  endpoints: Endpoint[];
  customParameters: CustomParameter[];
  documentation: string;
}

const initialFormData: FormData = {
  name: "",
  description: "",
  apiType: "",
  provider: "",
  baseUrl: "",
  authType: "",
  apiKey: "",
  rateLimitPerHour: 1000,
  timeoutSeconds: 30,
  endpoints: [{ path: "", method: "GET", description: "" }],
  customParameters: [],
  documentation: "",
};

export default function AddExternalAPIDialog({
  onSuccess,
}: {
  onSuccess?: () => void;
}) {
  const [open, setOpen] = useState(false);
  const [formData, setFormData] = useState<FormData>(initialFormData);
  const [isSubmitting, setIsSubmitting] = useState(false);

  // Calculate completeness percentage
  const calculateCompleteness = (): number => {
    let score = 0;
    const weights = {
      name: 15,
      description: 10,
      apiType: 10,
      provider: 10,
      baseUrl: 15,
      authType: 10,
      apiKey: 10,
      endpoints: 15,
      documentation: 5,
    };

    if (formData.name.trim()) score += weights.name;
    if (formData.description.trim()) score += weights.description;
    if (formData.apiType) score += weights.apiType;
    if (formData.provider.trim()) score += weights.provider;
    if (formData.baseUrl.trim()) score += weights.baseUrl;
    if (formData.authType) score += weights.authType;
    if (formData.apiKey.trim()) score += weights.apiKey;
    if (formData.endpoints.some((e) => e.path.trim() && e.description.trim()))
      score += weights.endpoints;
    if (formData.documentation.trim()) score += weights.documentation;

    return score;
  };

  const completeness = calculateCompleteness();

  const handleAddEndpoint = () => {
    setFormData({
      ...formData,
      endpoints: [
        ...formData.endpoints,
        { path: "", method: "GET", description: "" },
      ],
    });
  };

  const handleRemoveEndpoint = (index: number) => {
    setFormData({
      ...formData,
      endpoints: formData.endpoints.filter((_, i) => i !== index),
    });
  };

  const handleEndpointChange = (
    index: number,
    field: keyof Endpoint,
    value: string
  ) => {
    const newEndpoints = [...formData.endpoints];
    newEndpoints[index] = { ...newEndpoints[index], [field]: value };
    setFormData({ ...formData, endpoints: newEndpoints });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);

    try {
      await uilConnectorApi.create({
        name: formData.name,
        description: formData.description,
        apiType: formData.apiType,
        provider: formData.provider,
        baseUrl: formData.baseUrl,
        authType: formData.authType,
        encryptedCredentials: formData.apiKey, // In production, this would be encrypted
        rateLimitPerHour: formData.rateLimitPerHour,
        timeoutSeconds: formData.timeoutSeconds,
        endpoints: formData.endpoints,
        customParameters: formData.customParameters,
        documentation: formData.documentation,
        completenessPercentage: completeness,
      });

      toast.success("External API added successfully!");
      setFormData(initialFormData);
      setOpen(false);
      onSuccess?.();
    } catch (error: any) {
      toast.error(error.message || "Failed to add external API");
    } finally {
      setIsSubmitting(false);
    }
  };

  return (
    <Dialog open={open} onOpenChange={setOpen}>
      <DialogTrigger asChild>
        <Button>
          <Plus className="h-4 w-4 mr-2" />
          Add External API
        </Button>
      </DialogTrigger>
      <DialogContent className="max-w-3xl max-h-[90vh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>Add External API Connector</DialogTitle>
          <DialogDescription>
            Register a new external API in the Universal Integration Layer (UIL)
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit} className="space-y-6">
          {/* Completeness Badge */}
          <div className="flex items-center justify-between p-4 bg-muted rounded-lg">
            <div>
              <p className="text-sm font-medium">Documentation Completeness</p>
              <p className="text-xs text-muted-foreground">
                Fill all fields to reach 100%
              </p>
            </div>
            <Badge
              variant={
                completeness >= 80
                  ? "default"
                  : completeness >= 50
                  ? "secondary"
                  : "destructive"
              }
              className="text-lg px-4 py-2"
            >
              {completeness}%
            </Badge>
          </div>

          {/* Basic Information */}
          <div className="space-y-4">
            <h3 className="font-semibold">Basic Information</h3>
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="name">
                  API Name <span className="text-destructive">*</span>
                </Label>
                <Input
                  id="name"
                  value={formData.name}
                  onChange={(e) =>
                    setFormData({ ...formData, name: e.target.value })
                  }
                  placeholder="e.g., Epic FHIR API"
                  required
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="provider">
                  Provider <span className="text-destructive">*</span>
                </Label>
                <Input
                  id="provider"
                  value={formData.provider}
                  onChange={(e) =>
                    setFormData({ ...formData, provider: e.target.value })
                  }
                  placeholder="e.g., Epic Systems"
                  required
                />
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="description">Description</Label>
              <Textarea
                id="description"
                value={formData.description}
                onChange={(e) =>
                  setFormData({ ...formData, description: e.target.value })
                }
                placeholder="Describe what this API does..."
                rows={3}
              />
            </div>
          </div>

          {/* Technical Configuration */}
          <div className="space-y-4">
            <h3 className="font-semibold">Technical Configuration</h3>
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="apiType">
                  API Type <span className="text-destructive">*</span>
                </Label>
                <Select
                  value={formData.apiType}
                  onValueChange={(value) =>
                    setFormData({ ...formData, apiType: value })
                  }
                  required
                >
                  <SelectTrigger>
                    <SelectValue placeholder="Select type" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="REST">REST</SelectItem>
                    <SelectItem value="SOAP">SOAP</SelectItem>
                    <SelectItem value="GraphQL">GraphQL</SelectItem>
                    <SelectItem value="FHIR">FHIR</SelectItem>
                    <SelectItem value="HL7">HL7</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <div className="space-y-2">
                <Label htmlFor="authType">
                  Authentication <span className="text-destructive">*</span>
                </Label>
                <Select
                  value={formData.authType}
                  onValueChange={(value) =>
                    setFormData({ ...formData, authType: value })
                  }
                  required
                >
                  <SelectTrigger>
                    <SelectValue placeholder="Select method" />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="API_KEY">API Key</SelectItem>
                    <SelectItem value="OAUTH2">OAuth 2.0</SelectItem>
                    <SelectItem value="BASIC">Basic Auth</SelectItem>
                    <SelectItem value="BEARER">Bearer Token</SelectItem>
                    <SelectItem value="NONE">None</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>

            <div className="space-y-2">
              <Label htmlFor="baseUrl">
                Base URL <span className="text-destructive">*</span>
              </Label>
              <Input
                id="baseUrl"
                value={formData.baseUrl}
                onChange={(e) =>
                  setFormData({ ...formData, baseUrl: e.target.value })
                }
                placeholder="https://api.example.com/v1"
                required
              />
            </div>

            <div className="space-y-2">
              <Label htmlFor="apiKey">API Key / Credentials</Label>
              <Input
                id="apiKey"
                type="password"
                value={formData.apiKey}
                onChange={(e) =>
                  setFormData({ ...formData, apiKey: e.target.value })
                }
                placeholder="Enter API key or credentials"
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label htmlFor="rateLimit">Rate Limit (per hour)</Label>
                <Input
                  id="rateLimit"
                  type="number"
                  value={formData.rateLimitPerHour}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      rateLimitPerHour: parseInt(e.target.value),
                    })
                  }
                />
              </div>
              <div className="space-y-2">
                <Label htmlFor="timeout">Timeout (seconds)</Label>
                <Input
                  id="timeout"
                  type="number"
                  value={formData.timeoutSeconds}
                  onChange={(e) =>
                    setFormData({
                      ...formData,
                      timeoutSeconds: parseInt(e.target.value),
                    })
                  }
                />
              </div>
            </div>
          </div>

          {/* Endpoints */}
          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <h3 className="font-semibold">Endpoints</h3>
              <Button
                type="button"
                variant="outline"
                size="sm"
                onClick={handleAddEndpoint}
              >
                <Plus className="h-4 w-4 mr-2" />
                Add Endpoint
              </Button>
            </div>
            {formData.endpoints.map((endpoint, index) => (
              <div
                key={index}
                className="grid grid-cols-12 gap-2 items-start p-4 border rounded-lg"
              >
                <div className="col-span-2">
                  <Select
                    value={endpoint.method}
                    onValueChange={(value) =>
                      handleEndpointChange(index, "method", value)
                    }
                  >
                    <SelectTrigger>
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="GET">GET</SelectItem>
                      <SelectItem value="POST">POST</SelectItem>
                      <SelectItem value="PUT">PUT</SelectItem>
                      <SelectItem value="DELETE">DELETE</SelectItem>
                      <SelectItem value="PATCH">PATCH</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
                <div className="col-span-4">
                  <Input
                    value={endpoint.path}
                    onChange={(e) =>
                      handleEndpointChange(index, "path", e.target.value)
                    }
                    placeholder="/patients"
                  />
                </div>
                <div className="col-span-5">
                  <Input
                    value={endpoint.description}
                    onChange={(e) =>
                      handleEndpointChange(index, "description", e.target.value)
                    }
                    placeholder="Description"
                  />
                </div>
                <div className="col-span-1">
                  {formData.endpoints.length > 1 && (
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon"
                      onClick={() => handleRemoveEndpoint(index)}
                    >
                      <Trash2 className="h-4 w-4 text-destructive" />
                    </Button>
                  )}
                </div>
              </div>
            ))}
          </div>

          {/* Custom Parameters */}
          <div className="space-y-4">
            <CustomParameterInput
              parameters={formData.customParameters}
              onChange={(params) =>
                setFormData({ ...formData, customParameters: params })
              }
            />
          </div>

          {/* Documentation */}
          <div className="space-y-4">
            <div className="flex items-center justify-between">
              <h3 className="font-semibold">Documentation</h3>
              <Button type="button" variant="outline" size="sm">
                <Upload className="h-4 w-4 mr-2" />
                Upload OpenAPI Spec
              </Button>
            </div>
            <Textarea
              value={formData.documentation}
              onChange={(e) =>
                setFormData({ ...formData, documentation: e.target.value })
              }
              placeholder="Additional documentation, notes, or links..."
              rows={4}
            />
          </div>

          {/* Actions */}
          <div className="flex justify-end gap-2">
            <Button
              type="button"
              variant="outline"
              onClick={() => setOpen(false)}
            >
              Cancel
            </Button>
            <Button type="submit" disabled={isSubmitting || completeness < 50}>
              {isSubmitting ? "Adding..." : "Add API Connector"}
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  );
}
