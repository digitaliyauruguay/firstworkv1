import { Outlet, useLocation } from 'react-router-dom';
import { Navbar } from '../components/shared/Navbar';
import { Footer } from '../components/shared/Footer';

export function RootLayout() {
  const location = useLocation();

  return (
    <div className="dark min-h-screen flex flex-col bg-background">
      <Navbar />
      <main className="flex-1">
        <div key={location.pathname} className="route-fade">
          <Outlet />
        </div>
      </main>
      <Footer />
    </div>
  );
}


