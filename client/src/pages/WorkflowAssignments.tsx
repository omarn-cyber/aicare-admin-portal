import DashboardLayout from "@/components/DashboardLayout";

export default function WorkflowAssignments() {
  return (
    <DashboardLayout>
      <div>
        <h1 className="text-3xl font-bold">Workflow Assignments</h1>
        <p className="text-muted-foreground mt-2">Manage workflow access control and assignments</p>
      </div>
    </DashboardLayout>
  );
}
