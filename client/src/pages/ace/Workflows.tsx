import DashboardLayout from "@/components/DashboardLayout";

export default function Workflows() {
  return (
    <DashboardLayout>
      <div>
        <h1 className="text-3xl font-bold">Workflows</h1>
        <p className="text-muted-foreground mt-2">Manage workflow definitions and steps</p>
      </div>
    </DashboardLayout>
  );
}
