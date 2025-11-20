import { useState } from "react";
import { Save, Bookmark, Trash2, Plus } from "lucide-react";
import { Button } from "@/components/ui/button";
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from "@/components/ui/popover";
import { Input } from "@/components/ui/input";
import { toast } from "sonner";

export interface FilterPreset {
  id: string;
  name: string;
  filters: Record<string, any>;
  createdAt: string;
}

interface FilterPresetsProps {
  currentFilters: Record<string, any>;
  onLoadPreset: (filters: Record<string, any>) => void;
  storageKey: string;
}

export default function FilterPresets({
  currentFilters,
  onLoadPreset,
  storageKey,
}: FilterPresetsProps) {
  const [open, setOpen] = useState(false);
  const [presetName, setPresetName] = useState("");
  const [showSaveInput, setShowSaveInput] = useState(false);

  const loadPresets = (): FilterPreset[] => {
    try {
      const stored = localStorage.getItem(storageKey);
      return stored ? JSON.parse(stored) : [];
    } catch (error) {
      console.error("Failed to load presets:", error);
      return [];
    }
  };

  const [presets, setPresets] = useState<FilterPreset[]>(loadPresets());

  const savePreset = () => {
    if (!presetName.trim()) {
      toast.error("Please enter a preset name");
      return;
    }

    const newPreset: FilterPreset = {
      id: Date.now().toString(),
      name: presetName.trim(),
      filters: currentFilters,
      createdAt: new Date().toISOString(),
    };

    const updatedPresets = [...presets, newPreset];
    setPresets(updatedPresets);
    localStorage.setItem(storageKey, JSON.stringify(updatedPresets));
    
    toast.success(`Preset "${presetName}" saved`);
    setPresetName("");
    setShowSaveInput(false);
  };

  const deletePreset = (id: string) => {
    const updatedPresets = presets.filter((p) => p.id !== id);
    setPresets(updatedPresets);
    localStorage.setItem(storageKey, JSON.stringify(updatedPresets));
    toast.success("Preset deleted");
  };

  const applyPreset = (preset: FilterPreset) => {
    onLoadPreset(preset.filters);
    toast.success(`Applied preset "${preset.name}"`);
    setOpen(false);
  };

  return (
    <Popover open={open} onOpenChange={setOpen}>
      <PopoverTrigger asChild>
        <Button variant="outline" size="sm">
          <Bookmark className="h-4 w-4 mr-2" />
          Filter Presets
        </Button>
      </PopoverTrigger>
      <PopoverContent className="w-[320px]" align="start">
        <div className="space-y-4">
          <div className="flex items-center justify-between">
            <h4 className="font-semibold text-sm">Saved Filters</h4>
            <Button
              variant="ghost"
              size="sm"
              onClick={() => setShowSaveInput(!showSaveInput)}
            >
              <Plus className="h-4 w-4" />
            </Button>
          </div>

          {showSaveInput && (
            <div className="flex gap-2">
              <Input
                placeholder="Preset name"
                value={presetName}
                onChange={(e) => setPresetName(e.target.value)}
                onKeyDown={(e) => {
                  if (e.key === "Enter") savePreset();
                }}
              />
              <Button size="sm" onClick={savePreset}>
                <Save className="h-4 w-4" />
              </Button>
            </div>
          )}

          <div className="space-y-2 max-h-[300px] overflow-y-auto">
            {presets.length === 0 ? (
              <p className="text-sm text-muted-foreground text-center py-4">
                No saved presets
              </p>
            ) : (
              presets.map((preset) => (
                <div
                  key={preset.id}
                  className="flex items-center justify-between p-2 hover:bg-accent rounded group"
                >
                  <button
                    className="flex-1 text-left text-sm"
                    onClick={() => applyPreset(preset)}
                  >
                    {preset.name}
                  </button>
                  <Button
                    variant="ghost"
                    size="sm"
                    className="opacity-0 group-hover:opacity-100 h-8 w-8 p-0"
                    onClick={() => deletePreset(preset.id)}
                  >
                    <Trash2 className="h-4 w-4" />
                  </Button>
                </div>
              ))
            )}
          </div>
        </div>
      </PopoverContent>
    </Popover>
  );
}
