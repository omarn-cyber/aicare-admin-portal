import DashboardLayout from "@/components/DashboardLayout";

export default function AuditLogs() {
  return (
    <DashboardLayout>
      <div>
        <h1 className="text-3xl font-bold">Audit Logs</h1>
        <p className="text-muted-foreground mt-2">View system activity and audit trail</p>
      </div>
    </DashboardLayout>
  );
}
