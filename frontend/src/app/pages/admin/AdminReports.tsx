import { AlertCircle, CheckCircle2, X, Flag } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { Select } from '../../components/ui/Select';

export function AdminReports() {
  const reports = [
    {
      id: 1,
      type: 'job',
      title: 'Suspicious job listing',
      description: 'This job posting asks for money upfront for training materials.',
      reportedBy: 'User #1247',
      reportedItem: 'Kitchen Assistant at City Restaurant',
      status: 'pending',
      reportedAt: '2 hours ago',
    },
    {
      id: 2,
      type: 'company',
      title: 'Unverified company',
      description: 'Company website does not exist and phone number is disconnected.',
      reportedBy: 'User #892',
      reportedItem: 'ABC Logistics Inc',
      status: 'pending',
      reportedAt: '1 day ago',
    },
    {
      id: 3,
      type: 'worker',
      title: 'Inappropriate profile',
      description: 'Profile contains offensive language and inappropriate content.',
      reportedBy: 'Company #45',
      reportedItem: 'Worker Profile #543',
      status: 'resolved',
      reportedAt: '3 days ago',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold mb-2">Reports & Flags</h1>
          <p className="text-muted-foreground">Review user-submitted reports and take action</p>
        </div>

        {/* Filters */}
        <Card className="p-6 mb-8" variant="bordered">
          <div className="grid md:grid-cols-3 gap-4">
            <Select defaultValue="pending">
              <option value="all">All Status</option>
              <option value="pending">Pending</option>
              <option value="resolved">Resolved</option>
              <option value="dismissed">Dismissed</option>
            </Select>
            <Select defaultValue="all">
              <option value="all">All Types</option>
              <option value="job">Job Listings</option>
              <option value="company">Companies</option>
              <option value="worker">Workers</option>
            </Select>
            <Select defaultValue="recent">
              <option value="recent">Most Recent</option>
              <option value="oldest">Oldest First</option>
            </Select>
          </div>
        </Card>

        {/* Stats */}
        <div className="grid sm:grid-cols-3 gap-4 mb-8">
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-yellow-400">3</p>
            <p className="text-sm text-muted-foreground">Pending</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-green-400">18</p>
            <p className="text-sm text-muted-foreground">Resolved</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-muted-foreground">7</p>
            <p className="text-sm text-muted-foreground">Dismissed</p>
          </Card>
        </div>

        {/* Reports List */}
        <div className="space-y-6">
          {reports.map((report) => (
            <Card key={report.id} className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row gap-6">
                <div className="flex-1">
                  <div className="flex items-start gap-4 mb-4">
                    <div className={`w-12 h-12 rounded-xl flex items-center justify-center flex-shrink-0 ${
                      report.status === 'pending' ? 'bg-yellow-500/10' : 'bg-green-500/10'
                    }`}>
                      {report.status === 'pending' ? (
                        <Flag className="w-6 h-6 text-yellow-400" />
                      ) : (
                        <CheckCircle2 className="w-6 h-6 text-green-400" />
                      )}
                    </div>
                    <div className="flex-1">
                      <div className="flex items-center gap-3 mb-2">
                        <h3 className="text-xl font-semibold">{report.title}</h3>
                        {report.status === 'pending' && <Badge variant="warning">Pending</Badge>}
                        {report.status === 'resolved' && <Badge variant="success">Resolved</Badge>}
                      </div>
                      <div className="flex items-center gap-2 text-sm text-muted-foreground mb-3">
                        <Badge variant="purple" className="text-xs">
                          {report.type === 'job' ? 'Job Listing' : report.type === 'company' ? 'Company' : 'Worker'}
                        </Badge>
                        <span>•</span>
                        <span>Reported {report.reportedAt}</span>
                      </div>
                    </div>
                  </div>

                  <div className="mb-4">
                    <p className="text-sm font-medium mb-2">Reported Item:</p>
                    <p className="text-sm text-muted-foreground mb-4">{report.reportedItem}</p>

                    <p className="text-sm font-medium mb-2">Report Details:</p>
                    <p className="text-sm text-muted-foreground mb-4">{report.description}</p>

                    <p className="text-xs text-muted-foreground">Reported by: {report.reportedBy}</p>
                  </div>
                </div>

                {report.status === 'pending' && (
                  <div className="lg:min-w-[200px] space-y-3">
                    <Button variant="gradient" fullWidth>
                      <CheckCircle2 className="w-4 h-4" />
                      Take Action
                    </Button>
                    <Button variant="outline" fullWidth>
                      <X className="w-4 h-4" />
                      Dismiss
                    </Button>
                    <Button variant="outline" fullWidth size="sm">
                      View Details
                    </Button>
                  </div>
                )}
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State */}
        {reports.filter(r => r.status === 'pending').length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <CheckCircle2 className="w-16 h-16 mx-auto mb-4 text-green-400" />
            <h3 className="text-xl font-semibold mb-2">All clear!</h3>
            <p className="text-muted-foreground">
              No pending reports to review at the moment
            </p>
          </Card>
        )}
      </div>
    </div>
  );
}

