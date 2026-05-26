import { CheckCircle2, X, Building2, MapPin, Mail, Phone, Globe } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { Select } from '../../components/ui/Select';

export function AdminCompanies() {
  const companies = [
    {
      id: 1,
      name: 'Sunshine Café',
      email: 'jobs@sunshinecafe.com',
      phone: '(555) 987-6543',
      location: 'New York, NY',
      website: 'www.sunshinecafe.com',
      industry: 'Gastronomy',
      description: 'A friendly neighborhood café serving fresh coffee and homemade pastries.',
      registeredAt: '1 hour ago',
      status: 'pending',
    },
    {
      id: 2,
      name: 'QuickShip Logistics',
      email: 'hr@quickship.com',
      phone: '(555) 876-5432',
      location: 'Los Angeles, CA',
      website: 'www.quickship.com',
      industry: 'Logistics',
      description: 'Fast and reliable shipping solutions for businesses of all sizes.',
      registeredAt: '3 hours ago',
      status: 'pending',
    },
    {
      id: 3,
      name: 'FreshMart',
      email: 'hiring@freshmart.com',
      phone: '(555) 765-4321',
      location: 'Chicago, IL',
      website: 'www.freshmart.com',
      industry: 'Retail',
      description: 'Your neighborhood grocery store with fresh produce and quality products.',
      registeredAt: '2 days ago',
      status: 'approved',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold mb-2">Company Approvals</h1>
          <p className="text-muted-foreground">Review and verify company registrations</p>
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
              placeholder="Search by company name..."
              className="px-4 py-3 rounded-xl bg-input border border-border text-foreground"
            />
          </div>
        </Card>

        {/* Stats */}
        <div className="grid sm:grid-cols-3 gap-4 mb-8">
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-pink">5</p>
            <p className="text-sm text-muted-foreground">Pending</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-green-400">148</p>
            <p className="text-sm text-muted-foreground">Approved</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-red-400">8</p>
            <p className="text-sm text-muted-foreground">Rejected</p>
          </Card>
        </div>

        {/* Companies List */}
        <div className="space-y-6">
          {companies.map((company) => (
            <Card key={company.id} className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row gap-6">
                <div className="flex-1">
                  <div className="flex items-start gap-4 mb-4">
                    <div className="w-16 h-16 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center flex-shrink-0">
                      <Building2 className="w-8 h-8 text-white" />
                    </div>
                    <div className="flex-1">
                      <div className="flex items-center gap-3 mb-2">
                        <h3 className="text-xl font-semibold">{company.name}</h3>
                        {company.status === 'pending' && <Badge variant="warning">Pending Review</Badge>}
                        {company.status === 'approved' && <Badge variant="success">Approved</Badge>}
                      </div>
                      <p className="text-sm text-muted-foreground mb-2">
                        {company.industry}
                      </p>
                      <p className="text-sm text-muted-foreground">
                        Registered {company.registeredAt}
                      </p>
                    </div>
                  </div>

                  <p className="text-sm text-muted-foreground mb-4">{company.description}</p>

                  <div className="space-y-2">
                    <div className="flex items-center gap-2 text-sm">
                      <MapPin className="w-4 h-4 text-muted-foreground" />
                      <span>{company.location}</span>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Globe className="w-4 h-4 text-muted-foreground" />
                      <a href={`https://${company.website}`} className="text-accent hover:underline">
                        {company.website}
                      </a>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Mail className="w-4 h-4 text-muted-foreground" />
                      <span>{company.email}</span>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Phone className="w-4 h-4 text-muted-foreground" />
                      <span>{company.phone}</span>
                    </div>
                  </div>
                </div>

                {company.status === 'pending' && (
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
                      Request Info
                    </Button>
                  </div>
                )}
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State */}
        {companies.filter(c => c.status === 'pending').length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <CheckCircle2 className="w-16 h-16 mx-auto mb-4 text-green-400" />
            <h3 className="text-xl font-semibold mb-2">All caught up!</h3>
            <p className="text-muted-foreground">
              No pending company approvals at the moment
            </p>
          </Card>
        )}
      </div>
    </div>
  );
}

