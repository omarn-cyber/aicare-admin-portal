import { useState } from "react";
import { Calendar } from "@/components/ui/calendar";
import { Popover, PopoverContent, PopoverTrigger } from "@/components/ui/popover";
import { Button } from "@/components/ui/button";
import { CalendarIcon, X } from "lucide-react";
import { format } from "date-fns";

interface DateRangePickerProps {
  startDate: Date | null;
  endDate: Date | null;
  onStartDateChange: (date: Date | null) => void;
  onEndDateChange: (date: Date | null) => void;
  onClear: () => void;
  placeholder?: string;
}

export default function DateRangePicker({
  startDate,
  endDate,
  onStartDateChange,
  onEndDateChange,
  onClear,
  placeholder = "Select date range",
}: DateRangePickerProps) {
  const [startOpen, setStartOpen] = useState(false);
  const [endOpen, setEndOpen] = useState(false);

  const formatDateRange = () => {
    if (!startDate && !endDate) return placeholder;
    if (startDate && !endDate) return `From ${format(startDate, "MMM d, yyyy")}`;
    if (!startDate && endDate) return `Until ${format(endDate, "MMM d, yyyy")}`;
    return `${format(startDate!, "MMM d, yyyy")} - ${format(endDate!, "MMM d, yyyy")}`;
  };

  const hasSelection = startDate || endDate;

  return (
    <div className="flex items-center gap-2">
      <Popover open={startOpen} onOpenChange={setStartOpen}>
        <PopoverTrigger asChild>
          <Button
            variant="outline"
            className={`justify-start text-left font-normal ${
              !hasSelection && "text-muted-foreground"
            }`}
          >
            <CalendarIcon className="mr-2 h-4 w-4" />
            {formatDateRange()}
          </Button>
        </PopoverTrigger>
        <PopoverContent className="w-auto p-0" align="start">
          <div className="p-3 border-b">
            <p className="text-sm font-medium">Start Date</p>
          </div>
          <Calendar
            mode="single"
            selected={startDate || undefined}
            onSelect={(date) => {
              onStartDateChange(date || null);
              setStartOpen(false);
              if (date && !endDate) {
                setEndOpen(true);
              }
            }}
            initialFocus
          />
        </PopoverContent>
      </Popover>

      <Popover open={endOpen} onOpenChange={setEndOpen}>
        <PopoverTrigger asChild>
          <Button
            variant="outline"
            size="icon"
            className="h-10 w-10"
            title="Select end date"
          >
            <CalendarIcon className="h-4 w-4" />
          </Button>
        </PopoverTrigger>
        <PopoverContent className="w-auto p-0" align="start">
          <div className="p-3 border-b">
            <p className="text-sm font-medium">End Date</p>
          </div>
          <Calendar
            mode="single"
            selected={endDate || undefined}
            onSelect={(date) => {
              onEndDateChange(date || null);
              setEndOpen(false);
            }}
            disabled={(date) => (startDate ? date < startDate : false)}
            initialFocus
          />
        </PopoverContent>
      </Popover>

      {hasSelection && (
        <Button
          variant="ghost"
          size="icon"
          onClick={onClear}
          className="h-10 w-10"
          title="Clear date range"
        >
          <X className="h-4 w-4" />
        </Button>
      )}
    </div>
  );
}
