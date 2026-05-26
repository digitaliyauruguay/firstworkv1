import { useState } from 'react';
import { NavLink } from 'react-router-dom';
import { Menu, X, Briefcase, Users } from 'lucide-react';
import { Button } from '../ui/Button';
import { useAuth } from '../../hooks/useAuth';
import { useTranslation } from '../../../hooks/useTranslation';
import type { Locale } from '../../../i18n/index';

const navLinkClasses = ({ isActive }: { isActive: boolean }) =>
  `navbar-link text-sm pb-0.5 ${
    isActive ? 'navbar-active text-accent font-semibold' : 'text-foreground/85 hover:text-accent'
  }`;

const mobileLinkClasses = ({ isActive }: { isActive: boolean }) =>
  `navbar-mobile-link flex items-center gap-3 p-3 rounded-lg ${
    isActive ? 'bg-muted text-accent font-semibold' : 'text-foreground/85 hover:text-accent'
  }`;

export function Navbar() {
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const { user, logout } = useAuth();
  const { t, locale, setLocale, availableLocales } = useTranslation();

  return (
    <nav className="sticky top-0 z-50 border-b border-border bg-background/80 backdrop-blur-lg">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex items-center justify-between h-16">
          <NavLink to="/" className="flex items-center gap-2 group">
            <div className="w-8 h-8 rounded-lg bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center transition duration-200 ease-out group-hover:brightness-140">
              <Briefcase className="w-5 h-5 text-white transition duration-200 ease-out group-hover:brightness-190" />
            </div>
            <span className="text-xl font-semibold text-foreground/90 transition duration-200 ease-out group-hover:text-foreground group-hover:brightness-140">
              FirstWork
            </span>
          </NavLink>

          <div className="hidden md:flex items-center gap-6">
            <NavLink to="/jobs" className={navLinkClasses}>
              {t('navbar.findWork')}
            </NavLink>
            <NavLink to="/workers" className={navLinkClasses}>
              {t('navbar.findWorkers')}
            </NavLink>
            <NavLink to="/faq" className={navLinkClasses}>
              {t('navbar.faq')}
            </NavLink>
            <select
              value={locale}
              onChange={(event) => setLocale(event.target.value as Locale)}
              className="rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none transition hover:border-accent"
            >
              {availableLocales.map((localeOption: Locale) => (
                <option key={localeOption} value={localeOption}>
                  {t(`common.language.${localeOption}`)}
                </option>
              ))}
            </select>
            {user ? (
              <>
                <NavLink
                  to={user.role === 'worker' ? '/worker/dashboard' : user.role === 'company' ? '/company/dashboard' : '/admin/dashboard'}
                  className={navLinkClasses}
                >
                  <div className="flex items-center gap-2">
                    <span>{t('navbar.dashboard')}</span>
                    {user?.name && (
                      <span className="text-sm text-muted-foreground">— {user.name}</span>
                    )}
                  </div>
                </NavLink>
                <Button variant="outline" size="md" onClick={logout}>
                  {t('navbar.signOut')}
                </Button>
              </>
            ) : (
              <NavLink to="/auth" className="transition-transform hover:-translate-y-0.5 group-hover:brightness-140">
                <Button variant="gradient" size="md">
                  {t('navbar.getStarted')}
                </Button>
              </NavLink>
            )}
          </div>

          <button
            onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
            className="navbar-toggle md:hidden p-2 rounded-lg"
          >
            {mobileMenuOpen ? <X className="w-6 h-6" /> : <Menu className="w-6 h-6" />}
          </button>
        </div>
      </div>

      {mobileMenuOpen && (
        <div className="md:hidden border-t border-border bg-card">
          <div className="px-4 py-4 space-y-3">
            <NavLink to="/jobs" className={mobileLinkClasses} onClick={() => setMobileMenuOpen(false)}>
              <Briefcase className="w-5 h-5" />
              <span>{t('navbar.findWork')}</span>
            </NavLink>
            <NavLink to="/workers" className={mobileLinkClasses} onClick={() => setMobileMenuOpen(false)}>
              <Users className="w-5 h-5" />
              <span>{t('navbar.findWorkers')}</span>
            </NavLink>
            <NavLink
              to="/faq"
              className={({ isActive }) =>
                `navbar-mobile-link block p-3 rounded-lg transition-colors ${
                  isActive ? 'bg-muted text-accent font-semibold' : 'text-foreground/85 hover:text-accent hover:bg-muted'
                }`
              }
              onClick={() => setMobileMenuOpen(false)}
            >
              {t('navbar.faq')}
            </NavLink>
            <div className="p-3 rounded-lg border border-border">
              <label className="block text-xs font-medium text-muted-foreground mb-2">{t('common.language.' + locale)}</label>
              <select
                value={locale}
                onChange={(event) => setLocale(event.target.value as Locale)}
                className="w-full rounded-lg border border-border bg-background px-3 py-2 text-sm text-foreground outline-none"
              >
                {availableLocales.map((localeOption: Locale) => (
                  <option key={localeOption} value={localeOption}>
                    {t(`common.language.${localeOption}`)}
                  </option>
                ))}
              </select>
            </div>
            {user ? (
              <>
                <NavLink
                  to={user.role === 'worker' ? '/worker/dashboard' : user.role === 'company' ? '/company/dashboard' : '/admin/dashboard'}
                  className={mobileLinkClasses}
                  onClick={() => setMobileMenuOpen(false)}
                >
                    <div className="flex items-center justify-between w-full">
                      <span>{t('navbar.dashboard')}</span>
                      {user?.name && <span className="text-xs text-muted-foreground">{user.name}</span>}
                    </div>
                </NavLink>
                <button
                  onClick={() => {
                    logout();
                    setMobileMenuOpen(false);
                  }}
                  className="block w-full text-left"
                >
                  <Button variant="outline" size="lg" fullWidth>
                    {t('navbar.signOut')}
                  </Button>
                </button>
              </>
            ) : (
              <NavLink to="/auth" className="block transition-transform hover:-translate-y-0.5" onClick={() => setMobileMenuOpen(false)}>
                <Button variant="gradient" size="lg" fullWidth>
                  {t('navbar.getStarted')}
                </Button>
              </NavLink>
            )}
          </div>
        </div>
      )}
    </nav>
  );
}


