import { ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../../hooks/useAuth';
import type { UserRole } from '../../services/auth';

interface RequireAuthProps {
  children: ReactNode;
  requiredRole?: UserRole;
  requireEmailVerified?: boolean;
  requireApproval?: boolean;
}

export function RequireAuth({
  children,
  requiredRole,
  requireEmailVerified = true,
  requireApproval = true,
}: RequireAuthProps) {
  const { user, status } = useAuth();
  const location = useLocation();

  if (status === 'loading') {
    return null;
  }

  if (!user || status !== 'authenticated') {
    return <Navigate to="/auth" state={{ from: location.pathname }} replace />;
  }

  if (requiredRole && user.role !== requiredRole) {
    return <Navigate to="/" replace />;
  }

  if (requireEmailVerified && !user.emailVerified) {
    return <Navigate to="/verify-email" replace />;
  }

  if (requireApproval && !user.approved) {
    return <Navigate to="/pending-approval" replace />;
  }

  return <>{children}</>;
}


