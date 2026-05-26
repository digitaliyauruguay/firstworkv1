import { Link } from 'react-router-dom';
import { PlusCircle, Edit, Trash2, Users, Eye, MapPin, DollarSign } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { useTranslation } from '../../../hooks/useTranslation';

export function CompanyJobs() {
  const { t } = useTranslation();

  const jobs = [
    {
      id: 1,
      title: 'Kitchen Assistant',
      category: 'Gastronomy',
      location: 'New York, NY',
      salary: '$15/hr',
      type: 'Full-time',
      status: 'active',
      applicants: 8,
      views: 45,
      postedAt: '3 days ago',
    },
    {
      id: 2,
      title: 'Delivery Driver',
      category: 'Delivery',
      location: 'New York, NY',
      salary: '$12/hr + tips',
      type: 'Part-time',
      status: 'active',
      applicants: 12,
      views: 32,
      postedAt: '1 week ago',
    },
    {
      id: 3,
      title: 'Customer Service Rep',
      category: 'Customer Service',
      location: 'Remote',
      salary: '$16/hr',
      type: 'Full-time',
      status: 'active',
      applicants: 4,
      views: 10,
      postedAt: '2 days ago',
    },
    {
      id: 4,
      title: 'Warehouse Worker',
      category: 'Warehouse',
      location: 'Brooklyn, NY',
      salary: '$17/hr',
      type: 'Full-time',
      status: 'pending',
      applicants: 0,
      views: 0,
      postedAt: '1 hour ago',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-4 mb-8">
          <div>
            <h1 className="text-3xl font-bold mb-2">{t('company.jobs.title')}</h1>
            <p className="text-muted-foreground">{t('company.jobs.subtitle')}</p>
          </div>
          <Link to="/company/jobs/new">
            <Button variant="gradient" size="lg">
              <PlusCircle className="w-5 h-5" />
              {t('company.dashboard.postJob')}
            </Button>
          </Link>
        </div>

        {/* Stats */}
        <div className="grid sm:grid-cols-4 gap-4 mb-8">
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-purple">3</p>
            <p className="text-sm text-muted-foreground">{t('company.jobs.active')}</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-pink">1</p>
            <p className="text-sm text-muted-foreground">{t('company.jobs.pendingReview')}</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent">24</p>
            <p className="text-sm text-muted-foreground">{t('company.jobs.totalApplicants')}</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-muted-foreground">87</p>
            <p className="text-sm text-muted-foreground">{t('company.jobs.totalViews')}</p>
          </Card>
        </div>

        {/* Jobs List */}
        <div className="space-y-6">
          {jobs.map((job) => (
            <Card key={job.id} className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row lg:items-start justify-between gap-6">
                <div className="flex-1">
                  <div className="flex items-start justify-between mb-3">
                    <div>
                      <div className="flex items-center gap-3 mb-2">
                        <h3 className="text-xl font-semibold">{job.title}</h3>
                        <Badge variant={job.status === 'active' ? 'success' : 'warning'}>
                          {job.status === 'active' ? 'Active' : 'Pending Review'}
                        </Badge>
                      </div>
                      <div className="flex flex-wrap gap-2 mb-4">
                        <Badge variant="purple">{job.category}</Badge>
                        <Badge variant="default">{job.type}</Badge>
                      </div>
                    </div>
                  </div>

                  <div className="flex flex-wrap gap-4 text-sm text-muted-foreground mb-4">
                    <div className="flex items-center gap-1.5">
                      <MapPin className="w-4 h-4" />
                      {job.location}
                    </div>
                    <div className="flex items-center gap-1.5">
                      <DollarSign className="w-4 h-4" />
                      {job.salary}
                    </div>
                  </div>

                  {job.status === 'active' && (
                    <div className="flex flex-wrap gap-4 text-sm mb-4">
                      <div className="flex items-center gap-1.5">
                        <Users className="w-4 h-4 text-accent-purple" />
                        <span className="font-medium">{job.applicants} applicants</span>
                      </div>
                      <div className="flex items-center gap-1.5">
                        <Eye className="w-4 h-4 text-muted-foreground" />
                        <span>{job.views} views</span>
                      </div>
                    </div>
                  )}

                  <p className="text-sm text-muted-foreground">Posted {job.postedAt}</p>
                </div>

                <div className="flex lg:flex-col gap-2 min-w-[180px]">
                  {job.status === 'active' && (
                    <Link to="/company/applicants" className="flex-1">
                      <Button variant="gradient" fullWidth>
                        <Users className="w-4 h-4" />
                        View Applicants
                      </Button>
                    </Link>
                  )}
                  <Button variant="outline" fullWidth>
                    <Edit className="w-4 h-4" />
                    Edit
                  </Button>
                  <Button variant="outline" fullWidth>
                    <Trash2 className="w-4 h-4" />
                    Delete
                  </Button>
                </div>
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State */}
        {jobs.length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <PlusCircle className="w-16 h-16 mx-auto mb-4 text-muted-foreground" />
            <h3 className="text-xl font-semibold mb-2">{t('company.jobs.noListings')}</h3>
            <p className="text-muted-foreground mb-6">
              {t('company.jobs.createFirstJob')}
            </p>
            <Link to="/company/jobs/new">
              <Button variant="gradient" size="lg">
                {t('company.dashboard.postJob')}
              </Button>
            </Link>
          </Card>
        )}
      </div>
    </div>
  );
}


