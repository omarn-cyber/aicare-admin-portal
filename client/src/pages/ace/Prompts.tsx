import DashboardLayout from "@/components/DashboardLayout";

export default function Prompts() {
  return (
    <DashboardLayout>
      <div>
        <h1 className="text-3xl font-bold">Prompts</h1>
        <p className="text-muted-foreground mt-2">Manage prompt definitions and versions</p>
      </div>
    </DashboardLayout>
  );
}
