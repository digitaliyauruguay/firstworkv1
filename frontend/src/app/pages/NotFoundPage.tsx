import { Link } from 'react-router-dom';
import { Home, Search } from 'lucide-react';
import { Button } from '../components/ui/Button';
import { useTranslation } from '../../hooks/useTranslation';

export function NotFoundPage() {
  const { t } = useTranslation();

  return (
    <div className="min-h-screen flex items-center justify-center px-4">
      <div className="text-center max-w-md">
        <div className="w-24 h-24 mx-auto mb-8 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
          <Search className="w-12 h-12 text-white" />
        </div>
        <h1 className="text-6xl font-bold mb-4">404</h1>
        <h2 className="text-2xl font-semibold mb-4">{t('notFound.title')}</h2>
        <p className="text-muted-foreground mb-8">{t('notFound.description')}</p>
        <div className="flex flex-col sm:flex-row gap-4 justify-center">
          <Link to="/">
            <Button variant="gradient" size="lg">
              <Home className="w-5 h-5" />
              {t('notFound.goHome')}
            </Button>
          </Link>
          <Link to="/jobs">
            <Button variant="outline" size="lg">
              {t('notFound.browseJobs')}
            </Button>
          </Link>
        </div>
      </div>
    </div>
  );
}


