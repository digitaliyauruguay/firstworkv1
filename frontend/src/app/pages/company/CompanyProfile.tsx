import { Link } from 'react-router-dom';
import { Building2, MapPin, Globe, Mail, Phone, Edit, Briefcase, Users } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card, CardHeader, CardContent } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';
import { useTranslation } from '../../../hooks/useTranslation';

export function CompanyProfile() {
  const { t } = useTranslation();

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="flex items-center justify-between mb-8">
          <h1 className="text-3xl font-bold">{t('company.profile.heading')}</h1>
          <Button variant="gradient" size="md">
            <Edit className="w-4 h-4" />
            {t('company.profile.edit')}
          </Button>
        </div>

        {/* Company Card */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <div className="flex flex-col sm:flex-row items-start sm:items-center gap-6">
              <div className="w-24 h-24 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center flex-shrink-0">
                <Building2 className="w-12 h-12 text-white" />
              </div>
              <div className="flex-1">
                <h2 className="text-2xl font-bold mb-2">Sunshine Café</h2>
                <p className="text-muted-foreground mb-4">
                  A friendly neighborhood café serving fresh coffee and homemade pastries since 2020.
                </p>
                <div className="space-y-2">
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <MapPin className="w-4 h-4" />
                    <span>123 Main Street, New York, NY 10001</span>
                  </div>
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Globe className="w-4 h-4" />
                    <a href="https://sunshinecafe.com" className="text-accent hover:underline">
                      www.sunshinecafe.com
                    </a>
                  </div>
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Mail className="w-4 h-4" />
                    <a href="mailto:jobs@sunshinecafe.com" className="text-accent hover:underline">
                      jobs@sunshinecafe.com
                    </a>
                  </div>
                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Phone className="w-4 h-4" />
                    <span>(555) 987-6543</span>
                  </div>
                </div>
              </div>
              <Badge variant="success" className="text-sm px-4 py-2">
                {t('company.profile.verifiedCompany')}
              </Badge>
            </div>
          </CardHeader>
        </Card>

        {/* About */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <h3 className="text-xl font-semibold">{t('company.profile.aboutUs')}</h3>
          </CardHeader>
          <CardContent>
            <p className="text-muted-foreground leading-relaxed mb-4">
              {t('company.profile.aboutDescription1')}
            </p>
            <p className="text-muted-foreground leading-relaxed">
              {t('company.profile.aboutDescription2')}
            </p>
          </CardContent>
        </Card>

        {/* Company Details */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <h3 className="text-xl font-semibold">{t('company.profile.companyDetails')}</h3>
          </CardHeader>
          <CardContent>
            <div className="grid sm:grid-cols-2 gap-6">
              <div>
                <p className="text-sm text-muted-foreground mb-2">{t('company.profile.industry')}</p>
                <p className="font-medium">Gastronomy / Food Service</p>
              </div>
              <div>
                <p className="text-sm text-muted-foreground mb-2">{t('company.profile.companySize')}</p>
                <p className="font-medium">10-20 employees</p>
              </div>
              <div>
                <p className="text-sm text-muted-foreground mb-2">{t('company.profile.founded')}</p>
                <p className="font-medium">2020</p>
              </div>
              <div>
                <p className="text-sm text-muted-foreground mb-2">{t('company.profile.memberSince')}</p>
                <p className="font-medium">January 2026</p>
              </div>
            </div>
          </CardContent>
        </Card>

        {/* What We Offer */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <h3 className="text-xl font-semibold">{t('company.profile.whatWeOffer')}</h3>
          </CardHeader>
          <CardContent>
            <div className="space-y-3">
              <div className="flex items-start gap-3">
                <div className="w-2 h-2 rounded-full bg-accent-purple mt-2" />
                <p className="text-muted-foreground">{t('company.profile.training')}</p>
              </div>
              <div className="flex items-start gap-3">
                <div className="w-2 h-2 rounded-full bg-accent-purple mt-2" />
                <p className="text-muted-foreground">{t('company.profile.schedule')}</p>
              </div>
              <div className="flex items-start gap-3">
                <div className="w-2 h-2 rounded-full bg-accent-purple mt-2" />
                <p className="text-muted-foreground">{t('company.profile.discount')}</p>
              </div>
              <div className="flex items-start gap-3">
                <div className="w-2 h-2 rounded-full bg-accent-purple mt-2" />
                <p className="text-muted-foreground">{t('company.profile.growth')}</p>
              </div>
              <div className="flex items-start gap-3">
                <div className="w-2 h-2 rounded-full bg-accent-purple mt-2" />
                <p className="text-muted-foreground">{t('company.profile.supportive')}</p>
              </div>
            </div>
          </CardContent>
        </Card>

        {/* Active Jobs */}
        <Card variant="bordered">
          <CardHeader>
            <div className="flex items-center justify-between">
              <h3 className="text-xl font-semibold">Active Job Listings</h3>
              <Link to="/company/jobs">
                <Button variant="outline" size="sm">
                  View All
                </Button>
              </Link>
            </div>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              <div className="flex items-center justify-between p-4 rounded-lg bg-muted">
                <div>
                  <h4 className="font-semibold mb-1">Kitchen Assistant</h4>
                  <div className="flex items-center gap-4 text-sm text-muted-foreground">
                    <div className="flex items-center gap-1">
                      <Users className="w-4 h-4" />
                      <span>8 applicants</span>
                    </div>
                    <span>Posted 3 days ago</span>
                  </div>
                </div>
                <Badge variant="success">Active</Badge>
              </div>
              <div className="flex items-center justify-between p-4 rounded-lg bg-muted">
                <div>
                  <h4 className="font-semibold mb-1">Customer Service Rep</h4>
                  <div className="flex items-center gap-4 text-sm text-muted-foreground">
                    <div className="flex items-center gap-1">
                      <Users className="w-4 h-4" />
                      <span>4 applicants</span>
                    </div>
                    <span>Posted 2 days ago</span>
                  </div>
                </div>
                <Badge variant="success">Active</Badge>
              </div>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}


