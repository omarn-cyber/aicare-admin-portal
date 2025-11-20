import DashboardLayout from "@/components/DashboardLayout";

export default function Users() {
  return (
    <DashboardLayout>
      <div>
        <h1 className="text-3xl font-bold">Users</h1>
        <p className="text-muted-foreground mt-2">Manage system users</p>
      </div>
    </DashboardLayout>
  );
}
