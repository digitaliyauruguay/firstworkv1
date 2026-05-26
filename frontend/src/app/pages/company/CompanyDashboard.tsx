import { Link } from 'react-router-dom';
import { Briefcase, Users, Eye, PlusCircle, UserCheck, Clock } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card, CardContent } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { useTranslation } from '../../../hooks/useTranslation';

export function CompanyDashboard() {
  const { t } = useTranslation();

  const stats = [
    { label: t('company.dashboard.activeJobListings'), value: '3', icon: Briefcase, color: 'text-accent-purple' },
    { label: t('company.dashboard.totalApplicants'), value: '24', icon: Users, color: 'text-accent-pink' },
    { label: t('company.dashboard.profileViews'), value: '87', icon: Eye, color: 'text-accent' },
  ];

  const activeJobs = [
    {
      id: 1,
      title: 'Kitchen Assistant',
      location: 'New York, NY',
      applicants: 8,
      views: 45,
      postedAt: '3 days ago',
    },
    {
      id: 2,
      title: 'Delivery Driver',
      location: 'New York, NY',
      applicants: 12,
      views: 32,
      postedAt: '1 week ago',
    },
    {
      id: 3,
      title: 'Customer Service Rep',
      location: 'Remote',
      applicants: 4,
      views: 10,
      postedAt: '2 days ago',
    },
  ];

  const recentApplicants = [
    {
      id: 1,
      name: 'Maria G.',
      job: 'Kitchen Assistant',
      appliedAt: '2 hours ago',
      status: 'new',
    },
    {
      id: 2,
      name: 'James T.',
      job: 'Delivery Driver',
      appliedAt: '5 hours ago',
      status: 'new',
    },
    {
      id: 3,
      name: 'Sarah K.',
      job: 'Kitchen Assistant',
      appliedAt: '1 day ago',
      status: 'reviewed',
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl sm:text-4xl font-bold mb-2">{t('company.dashboard.welcome')}</h1>
          <p className="text-muted-foreground">{t('company.dashboard.subtitle')}</p>
        </div>

        {/* Quick Action */}
        <Link to="/company/jobs/new">
          <Button variant="gradient" size="xl" className="mb-8">
            <PlusCircle className="w-5 h-5" />
            {t('company.dashboard.postJob')}
          </Button>
        </Link>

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
          <Link to="/company/jobs">
            <Button variant="outline" fullWidth size="lg">
              <Briefcase className="w-5 h-5" />
              {t('company.dashboard.manageJobs')}
            </Button>
          </Link>
          <Link to="/company/applicants">
            <Button variant="outline" fullWidth size="lg">
              <UserCheck className="w-5 h-5" />
              {t('company.dashboard.viewApplicants')}
            </Button>
          </Link>
          <Link to="/workers">
            <Button variant="outline" fullWidth size="lg">
              <Users className="w-5 h-5" />
              {t('company.dashboard.findWorkers')}
            </Button>
          </Link>
          <Link to="/company/profile">
            <Button variant="outline" fullWidth size="lg">
              <Eye className="w-5 h-5" />
              {t('company.dashboard.companyProfile')}
            </Button>
          </Link>
        </div>

        <div className="grid lg:grid-cols-2 gap-8">
          {/* Active Jobs */}
          <div>
            <div className="flex items-center justify-between mb-6">
              <h2 className="text-2xl font-semibold">{t('company.dashboard.activeJobListings')}</h2>
              <Link to="/company/jobs">
                <Button variant="ghost" size="sm">
                  {t('company.profile.viewAll')}
                </Button>
              </Link>
            </div>
            <div className="space-y-4">
              {activeJobs.map((job) => (
                <Card key={job.id} className="p-6" variant="bordered">
                  <h3 className="font-semibold mb-2">{job.title}</h3>
                  <p className="text-sm text-muted-foreground mb-4">{job.location}</p>
                  <div className="flex items-center gap-4 text-sm mb-4">
                    <div className="flex items-center gap-1.5">
                      <Users className="w-4 h-4 text-accent-purple" />
                      <span>{job.applicants} {t('company.applicants.appliedTo')}</span>
                    </div>
                    <div className="flex items-center gap-1.5">
                      <Eye className="w-4 h-4 text-muted-foreground" />
                      <span>{job.views} {t('company.jobs.totalViews')}</span>
                    </div>
                  </div>
                  <p className="text-xs text-muted-foreground mb-4">{t('company.jobs.postedAt')} {job.postedAt}</p>
                  <Link to="/company/applicants">
                    <Button variant="gradient" fullWidth size="md">
                      {t('company.dashboard.viewApplicants')}
                    </Button>
                  </Link>
                </Card>
              ))}
            </div>
          </div>

          {/* Recent Applicants */}
          <div>
            <div className="flex items-center justify-between mb-6">
              <h2 className="text-2xl font-semibold">{t('company.dashboard.recentApplicants')}</h2>
              <Link to="/company/applicants">
                <Button variant="ghost" size="sm">
                  {t('company.profile.viewAll')}
                </Button>
              </Link>
            </div>
            <div className="space-y-4">
              {recentApplicants.map((applicant) => (
                <Card key={applicant.id} className="p-6" variant="bordered">
                  <div className="flex items-start justify-between mb-3">
                    <div className="flex items-center gap-3">
                      <div className="w-12 h-12 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
                        <Users className="w-6 h-6 text-white" />
                      </div>
                      <div>
                        <h3 className="font-semibold">{applicant.name}</h3>
                        <p className="text-sm text-muted-foreground">{t('company.applicants.appliedTo')} {applicant.job}</p>
                      </div>
                    </div>
                    {applicant.status === 'new' && (
                      <Badge variant="pink">{t('company.dashboard.applicantsNew')}</Badge>
                    )}
                    {applicant.status === 'reviewed' && (
                      <Badge variant="purple">{t('company.dashboard.applicantsReviewed')}</Badge>
                    )}
                  </div>
                  <p className="text-sm text-muted-foreground mb-4">
                    <Clock className="w-3 h-3 inline mr-1" />
                    {applicant.appliedAt}
                  </p>
                  <Link to="/company/applicants">
                    <Button variant="outline" fullWidth size="sm">
                      {t('company.applicants.viewFullProfile')}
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


