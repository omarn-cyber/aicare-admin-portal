import { useState, useRef } from "react";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Upload, FileSpreadsheet, AlertCircle, CheckCircle2, Download, X } from "lucide-react";
import { toast } from "sonner";
import * as XLSX from "xlsx";
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from "@/components/ui/table";
import { Badge } from "@/components/ui/badge";
import { Progress } from "@/components/ui/progress";

interface BatchImportProps {
  entityType: string;
  requiredFields: string[];
  optionalFields?: string[];
  onImport: (data: any[]) => Promise<{ success: number; failed: number; errors: any[] }>;
  sampleData?: any[];
}

interface ValidationError {
  row: number;
  field: string;
  message: string;
}

export default function BatchImport({
  entityType,
  requiredFields,
  optionalFields = [],
  onImport,
  sampleData,
}: BatchImportProps) {
  const [file, setFile] = useState<File | null>(null);
  const [parsedData, setParsedData] = useState<any[]>([]);
  const [validationErrors, setValidationErrors] = useState<ValidationError[]>([]);
  const [importing, setImporting] = useState(false);
  const [importProgress, setImportProgress] = useState(0);
  const [importResult, setImportResult] = useState<{ success: number; failed: number; errors: any[] } | null>(null);
  const fileInputRef = useRef<HTMLInputElement>(null);

  const handleFileSelect = (selectedFile: File) => {
    if (!selectedFile) return;

    const validTypes = [
      "text/csv",
      "application/vnd.ms-excel",
      "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
    ];

    if (!validTypes.includes(selectedFile.type) && !selectedFile.name.match(/\.(csv|xlsx|xls)$/i)) {
      toast.error("Please upload a CSV or Excel file");
      return;
    }

    setFile(selectedFile);
    parseFile(selectedFile);
  };

  const parseFile = (file: File) => {
    const reader = new FileReader();

    reader.onload = (e) => {
      try {
        const data = e.target?.result;
        let parsed: any[] = [];

        if (file.name.endsWith(".csv")) {
          // Parse CSV
          const text = data as string;
          const lines = text.split("\n").filter(line => line.trim());
          const headers = lines[0].split(",").map(h => h.trim().replace(/"/g, ""));
          
          parsed = lines.slice(1).map((line, index) => {
            const values = line.split(",").map(v => v.trim().replace(/"/g, ""));
            const row: any = { _rowNumber: index + 2 };
            headers.forEach((header, i) => {
              row[header] = values[i] || "";
            });
            return row;
          });
        } else {
          // Parse Excel
          const workbook = XLSX.read(data, { type: "binary" });
          const sheetName = workbook.SheetNames[0];
          const worksheet = workbook.Sheets[sheetName];
          parsed = XLSX.utils.sheet_to_json(worksheet, { defval: "" });
          parsed = parsed.map((row, index) => ({ ...row, _rowNumber: index + 2 }));
        }

        setParsedData(parsed);
        validateData(parsed);
        toast.success(`Parsed ${parsed.length} rows`);
      } catch (error) {
        console.error("Failed to parse file:", error);
        toast.error("Failed to parse file");
      }
    };

    if (file.name.endsWith(".csv")) {
      reader.readAsText(file);
    } else {
      reader.readAsBinaryString(file);
    }
  };

  const validateData = (data: any[]) => {
    const errors: ValidationError[] = [];

    data.forEach((row) => {
      requiredFields.forEach((field) => {
        if (!row[field] || row[field].toString().trim() === "") {
          errors.push({
            row: row._rowNumber,
            field,
            message: `Missing required field: ${field}`,
          });
        }
      });
    });

    setValidationErrors(errors);
  };

  const handleImport = async () => {
    if (validationErrors.length > 0) {
      toast.error("Please fix validation errors before importing");
      return;
    }

    setImporting(true);
    setImportProgress(0);

    try {
      const cleanData = parsedData.map(({ _rowNumber, ...rest }) => rest);
      
      // Simulate progress
      const progressInterval = setInterval(() => {
        setImportProgress(prev => Math.min(prev + 10, 90));
      }, 200);

      const result = await onImport(cleanData);
      
      clearInterval(progressInterval);
      setImportProgress(100);
      setImportResult(result);

      if (result.success > 0) {
        toast.success(`Successfully imported ${result.success} ${entityType}(s)`);
      }
      if (result.failed > 0) {
        toast.error(`Failed to import ${result.failed} ${entityType}(s)`);
      }
    } catch (error) {
      console.error("Import failed:", error);
      toast.error("Import failed");
    } finally {
      setImporting(false);
    }
  };

  const downloadSampleCSV = () => {
    if (!sampleData || sampleData.length === 0) return;

    const headers = [...requiredFields, ...optionalFields].join(",");
    const rows = sampleData.map(row => 
      [...requiredFields, ...optionalFields].map(field => row[field] || "").join(",")
    );
    const csv = [headers, ...rows].join("\n");

    const blob = new Blob([csv], { type: "text/csv" });
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = `${entityType}_sample.csv`;
    a.click();
    URL.revokeObjectURL(url);
  };

  const downloadErrorReport = () => {
    if (!importResult || importResult.errors.length === 0) return;

    const headers = "Row,Field,Error";
    const rows = importResult.errors.map(err => `${err.row},${err.field},${err.message}`);
    const csv = [headers, ...rows].join("\n");

    const blob = new Blob([csv], { type: "text/csv" });
    const url = URL.createObjectURL(blob);
    const a = document.createElement("a");
    a.href = url;
    a.download = `import_errors_${Date.now()}.csv`;
    a.click();
    URL.revokeObjectURL(url);
  };

  const reset = () => {
    setFile(null);
    setParsedData([]);
    setValidationErrors([]);
    setImportResult(null);
    setImportProgress(0);
    if (fileInputRef.current) {
      fileInputRef.current.value = "";
    }
  };

  return (
    <Card>
      <CardHeader>
        <CardTitle>Batch Import {entityType}</CardTitle>
        <CardDescription>
          Upload a CSV or Excel file to import multiple {entityType.toLowerCase()}s at once
        </CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        {!file ? (
          <div
            className="border-2 border-dashed rounded-lg p-12 text-center cursor-pointer hover:border-primary transition-colors"
            onClick={() => fileInputRef.current?.click()}
            onDragOver={(e) => e.preventDefault()}
            onDrop={(e) => {
              e.preventDefault();
              const droppedFile = e.dataTransfer.files[0];
              if (droppedFile) handleFileSelect(droppedFile);
            }}
          >
            <Upload className="h-12 w-12 mx-auto text-muted-foreground mb-4" />
            <p className="text-lg font-medium mb-2">Drop your file here or click to browse</p>
            <p className="text-sm text-muted-foreground">Supports CSV, XLS, XLSX files</p>
            <input
              ref={fileInputRef}
              type="file"
              accept=".csv,.xlsx,.xls"
              className="hidden"
              onChange={(e) => {
                const selectedFile = e.target.files?.[0];
                if (selectedFile) handleFileSelect(selectedFile);
              }}
            />
          </div>
        ) : (
          <div className="space-y-4">
            <div className="flex items-center justify-between p-4 bg-accent rounded-lg">
              <div className="flex items-center gap-3">
                <FileSpreadsheet className="h-8 w-8 text-primary" />
                <div>
                  <p className="font-medium">{file.name}</p>
                  <p className="text-sm text-muted-foreground">
                    {parsedData.length} rows • {validationErrors.length} errors
                  </p>
                </div>
              </div>
              <Button variant="ghost" size="sm" onClick={reset}>
                <X className="h-4 w-4" />
              </Button>
            </div>

            {validationErrors.length > 0 && (
              <div className="border border-destructive rounded-lg p-4">
                <div className="flex items-center gap-2 mb-2">
                  <AlertCircle className="h-5 w-5 text-destructive" />
                  <p className="font-medium text-destructive">
                    {validationErrors.length} Validation Error(s)
                  </p>
                </div>
                <div className="space-y-1 max-h-[200px] overflow-y-auto">
                  {validationErrors.slice(0, 10).map((error, index) => (
                    <p key={index} className="text-sm text-muted-foreground">
                      Row {error.row}: {error.message}
                    </p>
                  ))}
                  {validationErrors.length > 10 && (
                    <p className="text-sm text-muted-foreground italic">
                      ...and {validationErrors.length - 10} more errors
                    </p>
                  )}
                </div>
              </div>
            )}

            {parsedData.length > 0 && (
              <div className="border rounded-lg">
                <div className="p-3 border-b bg-accent/50">
                  <p className="font-medium text-sm">Preview (first 5 rows)</p>
                </div>
                <div className="overflow-x-auto max-h-[300px] overflow-y-auto">
                  <Table>
                    <TableHeader>
                      <TableRow>
                        <TableHead className="w-[60px]">Row</TableHead>
                        {[...requiredFields, ...optionalFields].map((field) => (
                          <TableHead key={field}>
                            {field}
                            {requiredFields.includes(field) && (
                              <Badge variant="destructive" className="ml-2 text-xs">
                                Required
                              </Badge>
                            )}
                          </TableHead>
                        ))}
                      </TableRow>
                    </TableHeader>
                    <TableBody>
                      {parsedData.slice(0, 5).map((row, index) => (
                        <TableRow key={index}>
                          <TableCell className="font-medium">{row._rowNumber}</TableCell>
                          {[...requiredFields, ...optionalFields].map((field) => {
                            const hasError = validationErrors.some(
                              (err) => err.row === row._rowNumber && err.field === field
                            );
                            return (
                              <TableCell
                                key={field}
                                className={hasError ? "bg-destructive/10 text-destructive" : ""}
                              >
                                {row[field] || "—"}
                              </TableCell>
                            );
                          })}
                        </TableRow>
                      ))}
                    </TableBody>
                  </Table>
                </div>
              </div>
            )}

            {importing && (
              <div className="space-y-2">
                <div className="flex items-center justify-between text-sm">
                  <span>Importing...</span>
                  <span>{importProgress}%</span>
                </div>
                <Progress value={importProgress} />
              </div>
            )}

            {importResult && (
              <div className="border rounded-lg p-4 bg-accent/50">
                <div className="flex items-center gap-2 mb-3">
                  <CheckCircle2 className="h-5 w-5 text-green-600" />
                  <p className="font-medium">Import Complete</p>
                </div>
                <div className="grid grid-cols-2 gap-4 text-sm">
                  <div>
                    <p className="text-muted-foreground">Successful</p>
                    <p className="text-2xl font-bold text-green-600">{importResult.success}</p>
                  </div>
                  <div>
                    <p className="text-muted-foreground">Failed</p>
                    <p className="text-2xl font-bold text-destructive">{importResult.failed}</p>
                  </div>
                </div>
                {importResult.errors.length > 0 && (
                  <Button
                    variant="outline"
                    size="sm"
                    className="mt-3"
                    onClick={downloadErrorReport}
                  >
                    <Download className="h-4 w-4 mr-2" />
                    Download Error Report
                  </Button>
                )}
              </div>
            )}

            <div className="flex items-center gap-3">
              <Button
                onClick={handleImport}
                disabled={importing || validationErrors.length > 0 || parsedData.length === 0}
                className="flex-1"
              >
                {importing ? "Importing..." : `Import ${parsedData.length} ${entityType}(s)`}
              </Button>
              <Button variant="outline" onClick={reset}>
                Cancel
              </Button>
            </div>
          </div>
        )}

        {sampleData && sampleData.length > 0 && (
          <div className="pt-4 border-t">
            <Button variant="outline" size="sm" onClick={downloadSampleCSV}>
              <Download className="h-4 w-4 mr-2" />
              Download Sample CSV
            </Button>
          </div>
        )}
      </CardContent>
    </Card>
  );
}
