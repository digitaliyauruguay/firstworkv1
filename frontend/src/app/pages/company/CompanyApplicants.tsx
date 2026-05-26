import { User, MapPin, Briefcase, Phone, Mail, CheckCircle2, X, FileText } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { Select } from '../../components/ui/Select';
import { useTranslation } from '../../../hooks/useTranslation';

export function CompanyApplicants() {
  const { t } = useTranslation();
  const applicants = [
    {
      id: 1,
      name: 'Maria Garcia',
      email: 'maria.garcia@email.com',
      phone: '(555) 123-4567',
      location: 'New York, NY',
      job: 'Kitchen Assistant',
      availability: 'Immediately',
      interests: ['Gastronomy', 'Customer Service'],
      bio: 'Friendly and eager to learn. I enjoy working with people and want to start my career in hospitality.',
      appliedAt: '2 hours ago',
      status: 'new',
      hasCV: true,
    },
    {
      id: 2,
      name: 'James Thompson',
      email: 'james.t@email.com',
      phone: '(555) 234-5678',
      location: 'Brooklyn, NY',
      job: 'Delivery Driver',
      availability: 'Within 2 weeks',
      interests: ['Delivery', 'Logistics'],
      bio: 'Reliable and hardworking. I have a valid driver\'s license and my own vehicle.',
      appliedAt: '5 hours ago',
      status: 'new',
      hasCV: false,
    },
    {
      id: 3,
      name: 'Sarah Kim',
      email: 'sarah.k@email.com',
      phone: '(555) 345-6789',
      location: 'Queens, NY',
      job: 'Kitchen Assistant',
      availability: 'Immediately',
      interests: ['Gastronomy', 'Retail'],
      bio: 'Great with customers and love helping people. Ready to start immediately.',
      appliedAt: '1 day ago',
      status: 'reviewed',
      hasCV: true,
    },
  ];

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-6xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <h1 className="text-3xl font-bold mb-2">{t('company.applicants.heading')}</h1>
          <p className="text-muted-foreground">{t('company.applicants.subtitle')}</p>
        </div>

        {/* Filters */}
        <Card className="p-6 mb-8" variant="bordered">
          <div className="grid md:grid-cols-3 gap-4">
            <Select defaultValue="">
              <option value="">{t('company.applicants.allJobs')}</option>
              <option value="kitchen">Kitchen Assistant</option>
              <option value="delivery">Delivery Driver</option>
              <option value="customer">Customer Service Rep</option>
            </Select>
            <Select defaultValue="">
              <option value="">{t('company.applicants.allStatus')}</option>
              <option value="new">{t('company.applicants.new')}</option>
              <option value="reviewed">{t('company.applicants.reviewed')}</option>
              <option value="contacted">{t('company.applicants.contacted')}</option>
            </Select>
            <Select defaultValue="recent">
              <option value="recent">{t('company.applicants.mostRecent')}</option>
              <option value="oldest">{t('company.applicants.oldestFirst')}</option>
            </Select>
          </div>
        </Card>

        {/* Stats */}
        <div className="grid sm:grid-cols-4 gap-4 mb-8">
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-purple">3</p>
            <p className="text-sm text-muted-foreground">{t('company.applicants.total')}</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent-pink">2</p>
            <p className="text-sm text-muted-foreground">{t('company.applicants.new')}</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-accent">1</p>
            <p className="text-sm text-muted-foreground">{t('company.applicants.reviewed')}</p>
          </Card>
          <Card className="p-4 text-center" variant="bordered">
            <p className="text-2xl font-bold text-muted-foreground">0</p>
            <p className="text-sm text-muted-foreground">{t('company.applicants.contacted')}</p>
          </Card>
        </div>

        {/* Applicants List */}
        <div className="space-y-6">
          {applicants.map((applicant) => (
            <Card key={applicant.id} className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row gap-6">
                <div className="flex-1">
                  <div className="flex items-start gap-4 mb-4">
                    <div className="w-16 h-16 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center flex-shrink-0">
                      <User className="w-8 h-8 text-white" />
                    </div>
                    <div className="flex-1">
                      <div className="flex items-center gap-3 mb-2">
                        <h3 className="text-xl font-semibold">{applicant.name}</h3>
                        {applicant.status === 'new' && <Badge variant="pink">{t('company.dashboard.applicantsNew')}</Badge>}
                        {applicant.status === 'reviewed' && <Badge variant="purple">{t('company.dashboard.applicantsReviewed')}</Badge>}
                      </div>
                      <p className="text-sm text-muted-foreground mb-3">
                        {t('company.applicants.appliedTo')} <span className="font-medium text-foreground">{applicant.job}</span>
                      </p>
                      <Badge variant="success" className="text-xs">
                        {t('company.applicants.available')} {applicant.availability}
                      </Badge>
                    </div>
                  </div>

                  <div className="space-y-3 mb-4">
                    <div className="flex items-center gap-2 text-sm">
                      <MapPin className="w-4 h-4 text-muted-foreground" />
                      <span>{applicant.location}</span>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Mail className="w-4 h-4 text-muted-foreground" />
                      <a href={`mailto:${applicant.email}`} className="text-accent hover:underline">
                        {applicant.email}
                      </a>
                    </div>
                    <div className="flex items-center gap-2 text-sm">
                      <Phone className="w-4 h-4 text-muted-foreground" />
                      <a href={`tel:${applicant.phone}`} className="text-accent hover:underline">
                        {applicant.phone}
                      </a>
                    </div>
                  </div>

                  <p className="text-sm text-muted-foreground mb-4">{applicant.bio}</p>

                  <div className="mb-4">
                    <p className="text-sm font-medium mb-2">{t('company.applicants.interestedIn')}</p>
                    <div className="flex flex-wrap gap-2">
                      {applicant.interests.map((interest) => (
                        <Badge key={interest} variant="purple" className="text-xs">
                          {interest}
                        </Badge>
                      ))}
                    </div>
                  </div>

                  {applicant.hasCV && (
                    <div className="flex items-center gap-2 p-3 rounded-lg bg-muted text-sm">
                      <FileText className="w-4 h-4 text-accent-purple" />
                      <span>{t('company.applicants.resumeAvailable')}</span>
                      <Button variant="ghost" size="sm" className="ml-auto">
                        {t('company.applicants.download')}
                      </Button>
                    </div>
                  )}

                  <p className="text-xs text-muted-foreground mt-4">Applied {applicant.appliedAt}</p>
                </div>

                <div className="lg:min-w-[200px] space-y-3">
                  <Button variant="gradient" fullWidth>
                    <CheckCircle2 className="w-4 h-4" />
                    {t('company.applicants.contactApplicant')}
                  </Button>
                  <Button variant="outline" fullWidth>
                    <X className="w-4 h-4" />
                    {t('company.applicants.notAFit')}
                  </Button>
                  <Button variant="outline" fullWidth>
                    {t('company.applicants.viewFullProfile')}
                  </Button>
                </div>
              </div>
            </Card>
          ))}
        </div>

        {/* Empty State */}
        {applicants.length === 0 && (
          <Card className="p-12 text-center" variant="bordered">
            <User className="w-16 h-16 mx-auto mb-4 text-muted-foreground" />
            <h3 className="text-xl font-semibold mb-2">{t('company.applicants.noApplicantsYet')}</h3>
            <p className="text-muted-foreground">
              {t('company.applicants.workersWillAppear')}
            </p>
          </Card>
        )}
      </div>
    </div>
  );
}

