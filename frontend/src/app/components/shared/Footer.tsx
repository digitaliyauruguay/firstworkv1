import { Link } from 'react-router-dom';
import { Briefcase, Mail, Heart } from 'lucide-react';
import { useTranslation } from '../../../hooks/useTranslation';

export function Footer() {
  const { t } = useTranslation();

  return (
    <footer className="border-t border-border bg-card mt-20">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-8">
          <div className="col-span-1 md:col-span-2">
            <Link to="/" className="flex items-center gap-2 mb-4">
              <div className="w-8 h-8 rounded-lg bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
                <Briefcase className="w-5 h-5 text-white" />
              </div>
              <span className="text-xl font-semibold">FirstWork</span>
            </Link>
            <p className="text-muted-foreground text-sm max-w-md mb-4">
              {t('footer.about')}
            </p>
            <div className="flex items-center gap-2 text-sm text-muted-foreground">
              <span>{t('footer.madeWith')}</span>
              <Heart className="w-4 h-4 text-accent-pink fill-accent-pink" />
              <span>{t('footer.forEveryone')}</span>
            </div>
          </div>

          <div>
            <h4 className="font-semibold mb-4">{t('footer.workers')}</h4>
            <ul className="space-y-3">
              <li>
                <Link to="/jobs" className="text-sm text-muted-foreground hover:text-accent transition-colors">
                  {t('footer.browseJobs')}
                </Link>
              </li>
              <li>
                <Link to="/auth" className="text-sm text-muted-foreground hover:text-accent transition-colors">
                  {t('footer.createProfile')}
                </Link>
              </li>
              <li>
                <Link to="/faq" className="text-sm text-muted-foreground hover:text-accent transition-colors">
                  {t('footer.howItWorks')}
                </Link>
              </li>
            </ul>
          </div>

          <div>
            <h4 className="font-semibold mb-4">{t('footer.companies')}</h4>
            <ul className="space-y-3">
              <li>
                <Link to="/workers" className="text-sm text-muted-foreground hover:text-accent transition-colors">
                  {t('footer.findWorkers')}
                </Link>
              </li>
              <li>
                <Link to="/auth" className="text-sm text-muted-foreground hover:text-accent transition-colors">
                  {t('footer.postJobs')}
                </Link>
              </li>
              <li>
                <Link to="/faq" className="text-sm text-muted-foreground hover:text-accent transition-colors">
                  {t('footer.pricing')}
                </Link>
              </li>
            </ul>
          </div>
        </div>

        <div className="border-t border-border mt-8 pt-8 flex flex-col md:flex-row items-center justify-between gap-4">
          <p className="text-sm text-muted-foreground">
            {t('footer.copyright')}
          </p>
          <div className="flex items-center gap-6">
            <Link to="/privacy" className="text-sm text-muted-foreground hover:text-accent transition-colors">
              {t('footer.privacy')}
            </Link>
            <Link to="/terms" className="text-sm text-muted-foreground hover:text-accent transition-colors">
              {t('footer.terms')}
            </Link>
            <a href="mailto:support@firstwork.com" className="flex items-center gap-2 text-sm text-muted-foreground hover:text-accent transition-colors">
              <Mail className="w-4 h-4" />
              {t('footer.contact')}
            </a>
          </div>
        </div>
      </div>
    </footer>
  );
}


