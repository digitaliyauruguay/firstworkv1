import { Link } from 'react-router-dom';
import { UserCheck, Building2, AlertCircle, Briefcase, TrendingUp, Users } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card, CardContent } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';

export function AdminDashboard() {
  const stats = [
    { label: 'Pending Workers', value: '12', icon: UserCheck, color: 'text-accent-purple', link: '/admin/workers' },
    { label: 'Pending Companies', value: '5', icon: Building2, color: 'text-accent-pink', link: '/admin/companies' },
    { label: 'Active Jobs', value: '48', icon: Briefcase, color: 'text-accent', link: '/admin/moderate' },
    { label: 'Total Reports', value: '3', icon: AlertCircle, color: 'text-yellow-400', link: '/admin/reports' },
  ];

  const recentActivity = [
    {
      id: 1,
      type: 'worker',
      title: 'New worker registration',
      description: 'Maria G. registered as a worker',
      time: '5 minutes ago',
    },
    {
      id: 2,
      type: 'company',
      title: 'New company registration',
      description: 'QuickShip Logistics registered',
      time: '1 hour ago',
    },
    {
      id: 3,
      type: 'job',
      title: 'New job posted',
      description: 'Kitchen Assistant at Sunshine Café',
      time: '2 hours ago',
    },
    {
      id: 4,
      type: 'report',
      title: 'Report submitted',
      description: 'Suspicious job listing reported',
      time: '3 hours ago',
    },
  ];

  const platformStats = [
    { label: 'Total Workers', value: '1,247' },
    { label: 'Total Companies', value: '156' },
    { label: 'Total Jobs Posted', value: '523' },
    { label: 'Successful Matches', value: '342' },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl sm:text-4xl font-bold mb-2">Admin Dashboard</h1>
          <p className="text-muted-foreground">Platform overview and pending approvals</p>
        </div>

        {/* Action Required Stats */}
        <div className="grid md:grid-cols-4 gap-6 mb-8">
          {stats.map((stat) => (
            <Link key={stat.label} to={stat.link}>
              <Card hover className="p-6" variant="bordered">
                <div className="flex items-center gap-4">
                  <div className="w-12 h-12 rounded-xl bg-muted flex items-center justify-center">
                    <stat.icon className={`w-6 h-6 ${stat.color}`} />
                  </div>
                  <div>
                    <p className="text-2xl font-bold">{stat.value}</p>
                    <p className="text-sm text-muted-foreground">{stat.label}</p>
                  </div>
                </div>
              </Card>
            </Link>
          ))}
        </div>

        {/* Quick Actions */}
        <div className="grid md:grid-cols-4 gap-4 mb-8">
          <Link to="/admin/workers">
            <Button variant="gradient" fullWidth size="lg">
              <UserCheck className="w-5 h-5" />
              Review Workers
            </Button>
          </Link>
          <Link to="/admin/companies">
            <Button variant="outline" fullWidth size="lg">
              <Building2 className="w-5 h-5" />
              Review Companies
            </Button>
          </Link>
          <Link to="/admin/moderate">
            <Button variant="outline" fullWidth size="lg">
              <Briefcase className="w-5 h-5" />
              Moderate Jobs
            </Button>
          </Link>
          <Link to="/admin/reports">
            <Button variant="outline" fullWidth size="lg">
              <AlertCircle className="w-5 h-5" />
              View Reports
            </Button>
          </Link>
        </div>

        <div className="grid lg:grid-cols-2 gap-8 mb-8">
          {/* Recent Activity */}
          <div>
            <h2 className="text-2xl font-semibold mb-6">Recent Activity</h2>
            <div className="space-y-4">
              {recentActivity.map((activity) => (
                <Card key={activity.id} className="p-6" variant="bordered">
                  <div className="flex items-start gap-4">
                    <div className="w-10 h-10 rounded-lg bg-muted flex items-center justify-center flex-shrink-0">
                      {activity.type === 'worker' && <UserCheck className="w-5 h-5 text-accent-purple" />}
                      {activity.type === 'company' && <Building2 className="w-5 h-5 text-accent-pink" />}
                      {activity.type === 'job' && <Briefcase className="w-5 h-5 text-accent" />}
                      {activity.type === 'report' && <AlertCircle className="w-5 h-5 text-yellow-400" />}
                    </div>
                    <div className="flex-1">
                      <h3 className="font-semibold mb-1">{activity.title}</h3>
                      <p className="text-sm text-muted-foreground mb-2">{activity.description}</p>
                      <p className="text-xs text-muted-foreground">{activity.time}</p>
                    </div>
                  </div>
                </Card>
              ))}
            </div>
          </div>

          {/* Platform Stats */}
          <div>
            <h2 className="text-2xl font-semibold mb-6">Platform Statistics</h2>
            <Card className="p-6 mb-6" variant="bordered">
              <div className="grid grid-cols-2 gap-6">
                {platformStats.map((stat) => (
                  <div key={stat.label} className="text-center">
                    <p className="text-3xl font-bold mb-2">{stat.value}</p>
                    <p className="text-sm text-muted-foreground">{stat.label}</p>
                  </div>
                ))}
              </div>
            </Card>

            <Card className="p-6" variant="bordered">
              <div className="flex items-center gap-4 mb-4">
                <TrendingUp className="w-8 h-8 text-green-400" />
                <div>
                  <p className="text-lg font-semibold">Growth This Month</p>
                  <p className="text-sm text-muted-foreground">+23% new registrations</p>
                </div>
              </div>
              <div className="space-y-3">
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Workers</span>
                  <span className="font-medium">+187</span>
                </div>
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Companies</span>
                  <span className="font-medium">+24</span>
                </div>
                <div className="flex items-center justify-between text-sm">
                  <span className="text-muted-foreground">Job Postings</span>
                  <span className="font-medium">+95</span>
                </div>
              </div>
            </Card>
          </div>
        </div>
      </div>
    </div>
  );
}


