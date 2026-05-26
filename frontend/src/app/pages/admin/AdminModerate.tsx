import { CheckCircle2, X, Briefcase, MapPin, DollarSign, Building2 } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { Select } from '../../components/ui/Select';

export function AdminModerate() {
  const jobs = [
    {
      id: 1,
      title: 'Kitchen Assistant',
      company: 'Sunshine Café',
      location: 'New York, NY',
      salary: '$15/hr',
      type: 'Full-time',
      category: 'Gastronomy',
      description: 'Help our kitchen team prepare meals. Training provided. No experience needed.',
      requirements: 'Friendly attitude and willingness to learn.',
      benefits: 'Free meals, flexible hours, career growth opportunities.',
      postedAt: '1 hour ago',
      status: 'pending',
    },
    {
      id: 2,
      title: 'Warehouse Worker',
      company: 'QuickShip Logistics',
      location: 'Los Angeles, CA',
      salary: '$17/hr',
      type: 'Full-time',
      category: 'Warehouse',
      description: 'Organize packages and prepare shipments. Physical work required.',
      requirements: 'Ability to lift 50lbs. Punctual and reliable.',
      benefits: 'Health insurance, paid training, overtime opportunities.',
      postedAt: '3 hours ago',
      status: 'pending',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold mb-2">Job Moderation</h1>
          <p className="text-muted-foreground">Review and approve job listings</p>
        </div>

        {/* Filters */}
        <Card className="p-6 mb-8" variant="bordered">
          <div className="grid md:grid-cols-3 gap-4">
            <Select defaultValue="pending">
              <option value="all">All Status</option>
              <option value="pending">Pending</option>
              <option value="approved">Approved</option>
              <option value="rejected">Rejected</option>
            </Select>
            <Select defaultValue="all">
              <option value="all">All Categories</option>
              <option value="gastronomy">Gastronomy</option>
              <option value="warehouse">Warehouse</option>
              <option value="retail">Retail</option>
              <option value="cleaning">Cleaning</option>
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
            <p className="text-2xl font-bold text-accent-purple">8</p>
            <p className="text-sm text-muted-foreground">Pending</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-green-400">487</p>
            <p className="text-sm text-muted-foreground">Approved</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-red-400">36</p>
            <p className="text-sm text-muted-foreground">Rejected</p>
          </Card>
        </div>

        {/* Jobs List */}
        <div className="space-y-6">
          {jobs.map((job) => (
            <Card key={job.id} className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row gap-6">
                <div className="flex-1">
                  <div className="flex items-start gap-4 mb-4">
                    <div className="w-12 h-12 rounded-xl bg-accent-purple/10 flex items-center justify-center flex-shrink-0">
                      <Briefcase className="w-6 h-6 text-accent-purple" />
                    </div>
                    <div className="flex-1">
                      <div className="flex items-center gap-3 mb-2">
                        <h3 className="text-xl font-semibold">{job.title}</h3>
                        <Badge variant="warning">Pending Review</Badge>
                      </div>
                      <div className="flex items-center gap-2 mb-3">
                        <Building2 className="w-4 h-4 text-muted-foreground" />
                        <p className="text-sm text-muted-foreground">{job.company}</p>
                      </div>
                      <div className="flex flex-wrap gap-2 mb-3">
                        <Badge variant="purple">{job.category}</Badge>
                        <Badge variant="default">{job.type}</Badge>
                      </div>
                    </div>
                  </div>

                  <div className="space-y-4 mb-4">
                    <div className="flex flex-wrap gap-4 text-sm text-muted-foreground">
                      <div className="flex items-center gap-1.5">
                        <MapPin className="w-4 h-4" />
                        {job.location}
                      </div>
                      <div className="flex items-center gap-1.5">
                        <DollarSign className="w-4 h-4" />
                        {job.salary}
                      </div>
                    </div>

                    <div>
                      <p className="text-sm font-semibold mb-2">Description:</p>
                      <p className="text-sm text-muted-foreground">{job.description}</p>
                    </div>

                    <div>
                      <p className="text-sm font-semibold mb-2">Requirements:</p>
                      <p className="text-sm text-muted-foreground">{job.requirements}</p>
                    </div>

                    <div>
                      <p className="text-sm font-semibold mb-2">What They Offer:</p>
                      <p className="text-sm text-muted-foreground">{job.benefits}</p>
                    </div>
                  </div>

                  <p className="text-xs text-muted-foreground">Posted {job.postedAt}</p>
                </div>

                <div className="lg:min-w-[200px] space-y-3">
                  <Button variant="gradient" fullWidth>
                    <CheckCircle2 className="w-4 h-4" />
                    Approve Job
                  </Button>
                  <Button variant="outline" fullWidth>
                    <X className="w-4 h-4" />
                    Reject Job
                  </Button>
                  <Button variant="outline" fullWidth size="sm">
                    Request Changes
                  </Button>
                </div>
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State */}
        {jobs.length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <CheckCircle2 className="w-16 h-16 mx-auto mb-4 text-green-400" />
            <h3 className="text-xl font-semibold mb-2">All jobs reviewed!</h3>
            <p className="text-muted-foreground">
              No pending job listings to moderate at the moment
            </p>
          </Card>
        )}
      </div>
    </div>
  );
}

