import { Link } from 'react-router-dom';
import { Briefcase, FileText, User, Upload, CheckCircle2, Clock, AlertCircle } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card, CardHeader, CardContent } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';

export function WorkerDashboard() {
  const stats = [
    { label: 'Applications Sent', value: '5', icon: FileText, color: 'text-accent-purple' },
    { label: 'In Review', value: '3', icon: Clock, color: 'text-accent-pink' },
    { label: 'Profile Views', value: '12', icon: User, color: 'text-accent' },
  ];

  const recentApplications = [
    {
      id: 1,
      job: 'Kitchen Assistant',
      company: 'Sunshine Café',
      status: 'pending',
      appliedAt: '2 days ago',
    },
    {
      id: 2,
      job: 'Warehouse Worker',
      company: 'QuickShip Logistics',
      status: 'reviewing',
      appliedAt: '3 days ago',
    },
    {
      id: 3,
      job: 'Retail Associate',
      company: 'FreshMart',
      status: 'pending',
      appliedAt: '5 days ago',
    },
  ];

  const recommendedJobs = [
    {
      id: 1,
      title: 'Delivery Driver',
      company: 'FastFood Express',
      location: 'Miami, FL',
      salary: '$12/hr + tips',
    },
    {
      id: 2,
      title: 'Customer Service Rep',
      company: 'TechSupport Inc',
      location: 'Phoenix, AZ',
      salary: '$16/hr',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl sm:text-4xl font-bold mb-2">Welcome back, Maria!</h1>
          <p className="text-muted-foreground">Here's what's happening with your job search</p>
        </div>

        {/* Account Status Alert */}
        <Card className="p-6 mb-8 border-accent-purple bg-accent-purple/5" variant="bordered">
          <div className="flex items-start gap-4">
            <CheckCircle2 className="w-6 h-6 text-accent-purple flex-shrink-0 mt-1" />
            <div className="flex-1">
              <h3 className="font-semibold mb-1">Your account is active</h3>
              <p className="text-sm text-muted-foreground">
                Your profile has been verified. You can now apply to jobs and be contacted by companies.
              </p>
            </div>
          </div>
        </Card>

        {/* Stats */}
        <div className="grid md:grid-cols-3 gap-6 mb-8">
          {stats.map((stat) => (
            <Card key={stat.label} className="p-6" variant="bordered">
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
          ))}
        </div>

        {/* Quick Actions */}
        <div className="grid md:grid-cols-4 gap-4 mb-8">
          <Link to="/jobs">
            <Button variant="gradient" fullWidth size="lg">
              <Briefcase className="w-5 h-5" />
              Browse Jobs
            </Button>
          </Link>
          <Link to="/worker/profile">
            <Button variant="outline" fullWidth size="lg">
              <User className="w-5 h-5" />
              View Profile
            </Button>
          </Link>
          <Link to="/worker/edit">
            <Button variant="outline" fullWidth size="lg">
              <FileText className="w-5 h-5" />
              Edit Profile
            </Button>
          </Link>
          <Link to="/worker/cv">
            <Button variant="outline" fullWidth size="lg">
              <Upload className="w-5 h-5" />
              Upload CV
            </Button>
          </Link>
        </div>

        <div className="grid lg:grid-cols-2 gap-8">
          {/* Recent Applications */}
          <div>
            <div className="flex items-center justify-between mb-6">
              <h2 className="text-2xl font-semibold">Recent Applications</h2>
              <Link to="/worker/applications">
                <Button variant="ghost" size="sm">
                  View All
                </Button>
              </Link>
            </div>
            <div className="space-y-4">
              {recentApplications.map((app) => (
                <Card key={app.id} className="p-6" variant="bordered">
                  <div className="flex items-start justify-between mb-3">
                    <div>
                      <h3 className="font-semibold mb-1">{app.job}</h3>
                      <p className="text-sm text-muted-foreground">{app.company}</p>
                    </div>
                    <Badge variant={app.status === 'reviewing' ? 'purple' : 'default'}>
                      {app.status === 'reviewing' ? 'In Review' : 'Pending'}
                    </Badge>
                  </div>
                  <p className="text-sm text-muted-foreground">Applied {app.appliedAt}</p>
                </Card>
              ))}
            </div>
          </div>

          {/* Recommended Jobs */}
          <div>
            <div className="flex items-center justify-between mb-6">
              <h2 className="text-2xl font-semibold">Recommended for You</h2>
            </div>
            <div className="space-y-4">
              {recommendedJobs.map((job) => (
                <Card key={job.id} hover className="p-6" variant="bordered">
                  <h3 className="font-semibold mb-1">{job.title}</h3>
                  <p className="text-sm text-muted-foreground mb-3">{job.company}</p>
                  <div className="flex flex-wrap gap-2 mb-4">
                    <Badge variant="purple">{job.salary}</Badge>
                    <Badge variant="default">{job.location}</Badge>
                  </div>
                  <Link to="/jobs">
                    <Button variant="gradient" fullWidth>
                      View & Apply
                    </Button>
                  </Link>
                </Card>
              ))}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}


