import { Link } from 'react-router-dom';
import { useTranslation } from '../../../hooks/useTranslation';
import { Briefcase, Users, CheckCircle2, ArrowRight, Heart, Shield, Clock, Star } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';

export function LandingPage() {
  const { t, translate } = useTranslation();

  return (
    <div className="min-h-screen">
      {/* Hero Section */}
      <section className="relative overflow-hidden">
        <div className="absolute inset-0 bg-gradient-to-br from-accent-purple/10 via-transparent to-accent-pink/10" />
        <div className="relative max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20 lg:py-32">
          <div className="grid gap-6 lg:grid-cols-2">
            <article className="rounded-[2rem] border border-border bg-card/80 p-10 shadow-xl backdrop-blur-xl">
              <span className="inline-flex items-center rounded-full bg-accent-purple/10 px-3 py-1 text-sm font-medium text-accent-purple mb-4">
                {t('landing.heroTag')}
              </span>
              <h2 className="text-4xl font-bold mb-5">{t('landing.heroHeadline')}</h2>
              <p className="text-lg text-muted-foreground mb-8">
                {t('landing.heroDescription')}
              </p>
              <div className="flex flex-col gap-4 sm:flex-row">
                <Link to="/jobs">
                  <Button variant="gradient" size="xl">
                    {t('landing.browseJobs')}
                  </Button>
                </Link>
                <Link to="/auth?role=worker">
                  <Button variant="outline" size="xl">
                    {t('landing.createProfile')}
                  </Button>
                </Link>
              </div>
            </article>

            <article className="rounded-[2rem] border border-border bg-card/80 p-10 shadow-xl backdrop-blur-xl">
              <span className="inline-flex items-center rounded-full bg-accent-pink/10 px-3 py-1 text-sm font-medium text-accent-pink mb-4">
                {t('landing.hireTag')}
              </span>
              <h2 className="text-4xl font-bold mb-5">{t('landing.hireHeadline')}</h2>
              <p className="text-lg text-muted-foreground mb-8">
                {t('landing.hireDescription')}
              </p>
              <div className="flex flex-col gap-4 sm:flex-row">
                <Link to="/workers">
                  <Button variant="gradient" size="xl">
                    {t('navbar.findWorkers')}
                  </Button>
                </Link>
                <Link to="/auth?role=company">
                  <Button variant="outline" size="xl">
                    {t('landing.createProfile')}
                  </Button>
                </Link>
              </div>
            </article>
          </div>
        </div>
      </section>

      {/* How It Works */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20">
        <div className="text-center mb-16">
          <h2 className="text-3xl sm:text-4xl font-bold mb-4">{t('landing.sectionTitle')}</h2>
          <p className="text-lg text-muted-foreground">
            {t('landing.sectionDescription')}
          </p>
        </div>
        <div className="grid gap-8 lg:grid-cols-2">
          <Card className="p-8" variant="bordered">
            <div className="flex items-center gap-4 mb-6">
              <div className="w-14 h-14 rounded-3xl bg-accent-purple/10 flex items-center justify-center">
                <CheckCircle2 className="w-7 h-7 text-accent-purple" />
              </div>
              <div>
                <p className="text-sm uppercase tracking-[0.2em] font-semibold text-accent-purple mb-1">{t('landing.workerPathLabel')}</p>
                <h3 className="text-2xl font-semibold">{t('landing.workerPathHeadline')}</h3>
              </div>
            </div>
            <div className="space-y-5 text-muted-foreground">
              <div>
                <p className="font-semibold text-foreground">1. {t('landing.workerStep1')}</p>
                <p className="mt-2">{t('landing.workerStep1Description')}</p>
              </div>
              <div>
                <p className="font-semibold text-foreground">2. {t('landing.workerStep2')}</p>
                <p className="mt-2">{t('landing.workerStep2Description')}</p>
              </div>
              <div>
                <p className="font-semibold text-foreground">3. {t('landing.workerStep3')}</p>
                <p className="mt-2">{t('landing.workerStep3Description')}</p>
              </div>
            </div>
          </Card>

          <Card className="p-8" variant="bordered">
            <div className="flex items-center gap-4 mb-6">
              <div className="w-14 h-14 rounded-3xl bg-accent-pink/10 flex items-center justify-center">
                <Briefcase className="w-7 h-7 text-accent-pink" />
              </div>
              <div>
                <p className="text-sm uppercase tracking-[0.2em] font-semibold text-accent-pink mb-1">{t('landing.businessPathLabel')}</p>
                <h3 className="text-2xl font-semibold">{t('landing.businessPathHeadline')}</h3>
              </div>
            </div>
            <div className="space-y-5 text-muted-foreground">
              <div>
                <p className="font-semibold text-foreground">1. {t('landing.businessStep1')}</p>
                <p className="mt-2">{t('landing.businessStep1Description')}</p>
              </div>
              <div>
                <p className="font-semibold text-foreground">2. {t('landing.businessStep2')}</p>
                <p className="mt-2">{t('landing.businessStep2Description')}</p>
              </div>
              <div>
                <p className="font-semibold text-foreground">3. {t('landing.businessStep3')}</p>
                <p className="mt-2">{t('landing.businessStep3Description')}</p>
              </div>
            </div>
          </Card>
        </div>
      </section>

      {/* Trust Section */}
      <section className="bg-card border-y border-border py-20">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="grid md:grid-cols-3 gap-8 text-center">
            <div>
              <Shield className="w-12 h-12 mx-auto mb-4 text-accent-purple" />
              <h3 className="text-xl font-semibold mb-2">{t('landing.trust.safeVerified')}</h3>
              <p className="text-muted-foreground">
                {t('landing.trust.safeVerifiedDescription')}
              </p>
            </div>
            <div>
              <Clock className="w-12 h-12 mx-auto mb-4 text-accent-pink" />
              <h3 className="text-xl font-semibold mb-2">{t('landing.trust.quickResponse')}</h3>
              <p className="text-muted-foreground">
                {t('landing.trust.quickResponseDescription')}
              </p>
            </div>
            <div>
              <Star className="w-12 h-12 mx-auto mb-4 text-accent" />
              <h3 className="text-xl font-semibold mb-2">{t('landing.trust.freeToUse')}</h3>
              <p className="text-muted-foreground">
                {t('landing.trust.freeToUseDescription')}
              </p>
            </div>
          </div>
        </div>
      </section>

      {/* Testimonials */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20">
        <div className="text-center mb-12">
          <h2 className="text-3xl sm:text-4xl font-bold mb-4">{t('landing.testimonials.title')}</h2>
          <p className="text-lg text-muted-foreground">{t('landing.testimonials.subtitle')}</p>
        </div>
        <div className="grid md:grid-cols-2 gap-8">
          {translate<{ quote: string; name: string; role: string; }[]>('landing.testimonials.cards')?.map((testimonial, index) => (
            <Card key={index} className="p-8" variant="bordered">
              <div className="flex items-center gap-1 mb-4">
                {[...Array(5)].map((_, i) => (
                  <Star key={i} className="w-5 h-5 fill-accent text-accent" />
                ))}
              </div>
              <p className="text-lg mb-6">"{testimonial.quote}"</p>
              <div className="flex items-center gap-4">
                <div className="w-12 h-12 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink" />
                <div>
                  <p className="font-semibold">{testimonial.name}</p>
                  <p className="text-sm text-muted-foreground">{testimonial.role}</p>
                </div>
              </div>
            </Card>
          ))}
        </div>
      </section>

      {/* Final CTA */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20">
        <Card className="relative overflow-hidden" variant="bordered">
          <div className="absolute inset-0 bg-gradient-to-r from-accent-purple/10 to-accent-pink/10" />
          <div className="relative p-12 text-center">
            <h2 className="text-3xl sm:text-4xl font-bold mb-4">{t('landing.finalCta.heading')}</h2>
            <p className="text-lg text-muted-foreground mb-8 max-w-2xl mx-auto">
              {t('landing.finalCta.description')}
            </p>
            <Link to="/auth">
              <Button variant="gradient" size="xl">
                {t('landing.finalCta.button')}
                <ArrowRight className="w-5 h-5" />
              </Button>
            </Link>
          </div>
        </Card>
      </section>
    </div>
  );
}


