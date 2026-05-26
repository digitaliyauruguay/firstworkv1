import { Clock, CheckCircle2, XCircle, MapPin, DollarSign, Calendar } from 'lucide-react';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { Button } from '../../components/ui/Button';

export function WorkerApplications() {
  const applications = [
    {
      id: 1,
      job: 'Kitchen Assistant',
      company: 'Sunshine Café',
      location: 'New York, NY',
      salary: '$15/hr',
      status: 'reviewing',
      appliedAt: '2 days ago',
      description: 'Help our kitchen team prepare meals. Training provided.',
    },
    {
      id: 2,
      job: 'Warehouse Worker',
      company: 'QuickShip Logistics',
      location: 'Los Angeles, CA',
      salary: '$16/hr',
      status: 'pending',
      appliedAt: '3 days ago',
      description: 'Organize packages and prepare shipments.',
    },
    {
      id: 3,
      job: 'Retail Associate',
      company: 'FreshMart',
      location: 'Chicago, IL',
      salary: '$14/hr',
      status: 'pending',
      appliedAt: '5 days ago',
      description: 'Help customers and stock shelves.',
    },
    {
      id: 4,
      job: 'Cleaning Specialist',
      company: 'CleanPro Services',
      location: 'Houston, TX',
      salary: '$15/hr',
      status: 'accepted',
      appliedAt: '1 week ago',
      description: 'Clean commercial spaces. All supplies provided.',
    },
    {
      id: 5,
      job: 'Delivery Driver',
      company: 'FastFood Express',
      location: 'Miami, FL',
      salary: '$12/hr + tips',
      status: 'rejected',
      appliedAt: '2 weeks ago',
      description: 'Deliver food to customers.',
    },
  ];

  const getStatusIcon = (status: string) => {
    switch (status) {
      case 'accepted':
        return <CheckCircle2 className="w-5 h-5 text-green-400" />;
      case 'rejected':
        return <XCircle className="w-5 h-5 text-red-400" />;
      case 'reviewing':
        return <Clock className="w-5 h-5 text-accent-purple" />;
      default:
        return <Clock className="w-5 h-5 text-muted-foreground" />;
    }
  };

  const getStatusBadge = (status: string) => {
    switch (status) {
      case 'accepted':
        return <Badge variant="success">Accepted</Badge>;
      case 'rejected':
        return <Badge variant="warning">Not Selected</Badge>;
      case 'reviewing':
        return <Badge variant="purple">In Review</Badge>;
      default:
        return <Badge variant="default">Pending</Badge>;
    }
  };

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl sm:text-4xl font-bold mb-2">My Applications</h1>
          <p className="text-muted-foreground">Track all your job applications in one place</p>
        </div>

        {/* Stats */}
        <div className="grid sm:grid-cols-4 gap-4 mb-8">
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-purple">5</p>
            <p className="text-sm text-muted-foreground">Total</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-pink">1</p>
            <p className="text-sm text-muted-foreground">In Review</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-green-400">1</p>
            <p className="text-sm text-muted-foreground">Accepted</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-muted-foreground">2</p>
            <p className="text-sm text-muted-foreground">Pending</p>
          </Card>
        </div>

        {/* Applications List */}
        <div className="space-y-6">
          {applications.map((app) => (
            <Card key={app.id} className="p-6" variant="bordered">
              <div className="flex items-start gap-4 mb-4">
                {getStatusIcon(app.status)}
                <div className="flex-1">
                  <div className="flex items-start justify-between mb-2">
                    <div>
                      <h3 className="text-xl font-semibold mb-1">{app.job}</h3>
                      <p className="text-muted-foreground">{app.company}</p>
                    </div>
                    {getStatusBadge(app.status)}
                  </div>

                  <p className="text-sm text-muted-foreground mb-4">{app.description}</p>

                  <div className="flex flex-wrap gap-4 text-sm text-muted-foreground mb-4">
                    <div className="flex items-center gap-1.5">
                      <MapPin className="w-4 h-4" />
                      {app.location}
                    </div>
                    <div className="flex items-center gap-1.5">
                      <DollarSign className="w-4 h-4" />
                      {app.salary}
                    </div>
                    <div className="flex items-center gap-1.5">
                      <Calendar className="w-4 h-4" />
                      Applied {app.appliedAt}
                    </div>
                  </div>

                  {app.status === 'accepted' && (
                    <div className="p-4 rounded-lg bg-green-500/10 border border-green-500/20">
                      <p className="text-sm text-green-400 font-medium mb-1">
                        Congratulations! The company wants to move forward.
                      </p>
                      <p className="text-sm text-muted-foreground">
                        They will contact you directly via email or phone soon.
                      </p>
                    </div>
                  )}

                  {app.status === 'rejected' && (
                    <div className="p-4 rounded-lg bg-muted">
                      <p className="text-sm text-muted-foreground">
                        The company decided to move forward with other candidates.
                        Don't give up—keep applying!
                      </p>
                    </div>
                  )}
                </div>
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State (hidden when there are applications) */}
        {applications.length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <Clock className="w-16 h-16 mx-auto mb-4 text-muted-foreground" />
            <h3 className="text-xl font-semibold mb-2">No applications yet</h3>
            <p className="text-muted-foreground mb-6">
              Start applying to jobs to see them here
            </p>
            <Button variant="gradient" size="lg">
              Browse Jobs
            </Button>
          </Card>
        )}
      </div>
    </div>
  );
}

