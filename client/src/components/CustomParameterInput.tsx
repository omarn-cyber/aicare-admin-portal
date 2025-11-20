import { useState } from "react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "@/components/ui/select";
import { Checkbox } from "@/components/ui/checkbox";
import { Plus, Trash2 } from "lucide-react";
import { Card } from "@/components/ui/card";

export interface CustomParameter {
  name: string;
  value: string;
  location: "header" | "query" | "body";
  required: boolean;
  description?: string;
}

interface CustomParameterInputProps {
  parameters: CustomParameter[];
  onChange: (parameters: CustomParameter[]) => void;
}

export default function CustomParameterInput({
  parameters,
  onChange,
}: CustomParameterInputProps) {
  const handleAddParameter = () => {
    onChange([
      ...parameters,
      {
        name: "",
        value: "",
        location: "header",
        required: false,
        description: "",
      },
    ]);
  };

  const handleRemoveParameter = (index: number) => {
    onChange(parameters.filter((_, i) => i !== index));
  };

  const handleUpdateParameter = (
    index: number,
    field: keyof CustomParameter,
    value: string | boolean
  ) => {
    const updated = [...parameters];
    updated[index] = { ...updated[index], [field]: value };
    onChange(updated);
  };

  return (
    <div className="space-y-4">
      <div className="flex items-center justify-between">
        <Label className="text-base font-semibold">Custom Parameters</Label>
        <Button
          type="button"
          variant="outline"
          size="sm"
          onClick={handleAddParameter}
        >
          <Plus className="h-4 w-4 mr-2" />
          Add Parameter
        </Button>
      </div>

      {parameters.length === 0 ? (
        <Card className="p-6 text-center text-muted-foreground">
          <p className="text-sm">
            No custom parameters yet. Click "Add Parameter" to define headers,
            query params, or body fields.
          </p>
        </Card>
      ) : (
        <div className="space-y-3">
          {parameters.map((param, index) => (
            <Card key={index} className="p-4">
              <div className="grid grid-cols-12 gap-3 items-start">
                {/* Parameter Name */}
                <div className="col-span-3">
                  <Label className="text-xs text-muted-foreground">Name</Label>
                  <Input
                    placeholder="api_key"
                    value={param.name}
                    onChange={(e) =>
                      handleUpdateParameter(index, "name", e.target.value)
                    }
                    className="mt-1"
                  />
                </div>

                {/* Parameter Value */}
                <div className="col-span-3">
                  <Label className="text-xs text-muted-foreground">Value</Label>
                  <Input
                    placeholder="your-value-here"
                    value={param.value}
                    onChange={(e) =>
                      handleUpdateParameter(index, "value", e.target.value)
                    }
                    className="mt-1"
                  />
                </div>

                {/* Location */}
                <div className="col-span-2">
                  <Label className="text-xs text-muted-foreground">
                    Location
                  </Label>
                  <Select
                    value={param.location}
                    onValueChange={(value) =>
                      handleUpdateParameter(
                        index,
                        "location",
                        value as "header" | "query" | "body"
                      )
                    }
                  >
                    <SelectTrigger className="mt-1">
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="header">Header</SelectItem>
                      <SelectItem value="query">Query</SelectItem>
                      <SelectItem value="body">Body</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Description */}
                <div className="col-span-3">
                  <Label className="text-xs text-muted-foreground">
                    Description (optional)
                  </Label>
                  <Input
                    placeholder="Brief description"
                    value={param.description || ""}
                    onChange={(e) =>
                      handleUpdateParameter(index, "description", e.target.value)
                    }
                    className="mt-1"
                  />
                </div>

                {/* Required Checkbox + Delete Button */}
                <div className="col-span-1 flex flex-col items-center gap-2 pt-5">
                  <div className="flex items-center space-x-1">
                    <Checkbox
                      id={`required-${index}`}
                      checked={param.required}
                      onCheckedChange={(checked) =>
                        handleUpdateParameter(index, "required", !!checked)
                      }
                    />
                    <Label
                      htmlFor={`required-${index}`}
                      className="text-xs cursor-pointer"
                    >
                      Req
                    </Label>
                  </div>
                  <Button
                    type="button"
                    variant="ghost"
                    size="sm"
                    onClick={() => handleRemoveParameter(index)}
                    className="h-8 w-8 p-0 text-destructive hover:text-destructive"
                  >
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
              </div>
            </Card>
          ))}
        </div>
      )}

      {parameters.length > 0 && (
        <p className="text-xs text-muted-foreground">
          {parameters.length} parameter{parameters.length !== 1 ? "s" : ""}{" "}
          defined •{" "}
          {parameters.filter((p) => p.required).length} required
        </p>
      )}
    </div>
  );
}
