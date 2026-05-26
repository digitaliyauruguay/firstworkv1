import { CheckCircle2, X, User, MapPin, Mail, Phone } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { Select } from '../../components/ui/Select';

export function AdminWorkers() {
  const workers = [
    {
      id: 1,
      name: 'Maria Garcia',
      email: 'maria.garcia@email.com',
      phone: '(555) 123-4567',
      location: 'New York, NY',
      interests: ['Gastronomy', 'Customer Service'],
      bio: 'Friendly and eager to learn. I enjoy working with people.',
      registeredAt: '5 minutes ago',
      status: 'pending',
    },
    {
      id: 2,
      name: 'James Thompson',
      email: 'james.t@email.com',
      phone: '(555) 234-5678',
      location: 'Brooklyn, NY',
      interests: ['Delivery', 'Logistics'],
      bio: 'Reliable and hardworking. I have a valid driver\'s license.',
      registeredAt: '2 hours ago',
      status: 'pending',
    },
    {
      id: 3,
      name: 'Sarah Kim',
      email: 'sarah.k@email.com',
      phone: '(555) 345-6789',
      location: 'Queens, NY',
      interests: ['Retail', 'Customer Service'],
      bio: 'Great with customers and love helping people.',
      registeredAt: '1 day ago',
      status: 'approved',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold mb-2">Worker Approvals</h1>
          <p className="text-muted-foreground">Review and approve worker registrations</p>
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
            <Select defaultValue="recent">
              <option value="recent">Most Recent</option>
              <option value="oldest">Oldest First</option>
            </Select>
            <input
              type="text"
              placeholder="Search by name or email..."
              className="px-4 py-3 rounded-xl bg-input border border-border text-foreground"
            />
          </div>
        </Card>

        {/* Stats */}
        <div className="grid sm:grid-cols-3 gap-4 mb-8">
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-purple">12</p>
            <p className="text-sm text-muted-foreground">Pending</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-green-400">1,189</p>
            <p className="text-sm text-muted-foreground">Approved</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-red-400">46</p>
            <p className="text-sm text-muted-foreground">Rejected</p>
          </Card>
        </div>

        {/* Workers List */}
        <div className="space-y-6">
          {workers.map((worker) => (
            <Card key={worker.id} className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row gap-6">
                <div className="flex-1">
                  <div className="flex items-start gap-4 mb-4">
                    <div className="w-16 h-16 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center flex-shrink-0">
                      <User className="w-8 h-8 text-white" />
                    </div>
                    <div className="flex-1">
                      <div className="flex items-center gap-3 mb-2">
                        <h3 className="text-xl font-semibold">{worker.name}</h3>
                        {worker.status === 'pending' && <Badge variant="warning">Pending Review</Badge>}
                        {worker.status === 'approved' && <Badge variant="success">Approved</Badge>}
                      </div>
                      <p className="text-sm text-muted-foreground">
                        Registered {worker.registeredAt}
                      </p>
                    </div>
                  </div>

                  <div className="space-y-2 mb-4">
                    <div className="flex items-center gap-2 text-sm">
                      <MapPin className="w-4 h-4 text-muted-foreground" />
                      <span>{worker.location}</span>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Mail className="w-4 h-4 text-muted-foreground" />
                      <span>{worker.email}</span>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Phone className="w-4 h-4 text-muted-foreground" />
                      <span>{worker.phone}</span>
                    </div>
                  </div>

                  <p className="text-sm text-muted-foreground mb-4">{worker.bio}</p>

                  <div>
                    <p className="text-sm font-medium mb-2">Interested in:</p>
                    <div className="flex flex-wrap gap-2">
                      {worker.interests.map((interest) => (
                        <Badge key={interest} variant="purple" className="text-xs">
                          {interest}
                        </Badge>
                      ))}
                    </div>
                  </div>
                </div>

                {worker.status === 'pending' && (
                  <div className="lg:min-w-[200px] space-y-3">
                    <Button variant="gradient" fullWidth>
                      <CheckCircle2 className="w-4 h-4" />
                      Approve
                    </Button>
                    <Button variant="outline" fullWidth>
                      <X className="w-4 h-4" />
                      Reject
                    </Button>
                    <Button variant="outline" fullWidth size="sm">
                      Send Message
                    </Button>
                  </div>
                )}
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State */}
        {workers.filter(w => w.status === 'pending').length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <CheckCircle2 className="w-16 h-16 mx-auto mb-4 text-green-400" />
            <h3 className="text-xl font-semibold mb-2">All caught up!</h3>
            <p className="text-muted-foreground">
              No pending worker approvals at the moment
            </p>
          </Card>
        )}
      </div>
    </div>
  );
}

