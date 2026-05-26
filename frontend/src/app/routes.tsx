import { createBrowserRouter } from 'react-router-dom';
import { RootLayout } from './layouts/RootLayout';
import { LandingPage } from './pages/public/LandingPage';
import { ExploreJobsPage } from './pages/public/ExploreJobsPage';
import { ExploreWorkersPage } from './pages/public/ExploreWorkersPage';
import { AuthPage } from './pages/public/AuthPage';
import { FAQPage } from './pages/public/FAQPage';
import { TermsPage } from './pages/public/TermsPage';
import { PrivacyPage } from './pages/public/PrivacyPage';
import { VerifyEmailPage } from './pages/public/VerifyEmailPage';
import { PendingApprovalPage } from './pages/public/PendingApprovalPage';
import { WorkerDashboard } from './pages/worker/WorkerDashboard';
import { WorkerProfile } from './pages/worker/WorkerProfile';
import { WorkerApplications } from './pages/worker/WorkerApplications';
import { WorkerEdit } from './pages/worker/WorkerEdit';
import { WorkerCV } from './pages/worker/WorkerCV';
import { CompanyDashboard } from './pages/company/CompanyDashboard';
import { CompanyCreateJob } from './pages/company/CompanyCreateJob';
import { CompanyJobs } from './pages/company/CompanyJobs';
import { CompanyApplicants } from './pages/company/CompanyApplicants';
import { CompanyProfile } from './pages/company/CompanyProfile';
import { AdminDashboard } from './pages/admin/AdminDashboard';
import { AdminWorkers } from './pages/admin/AdminWorkers';
import { AdminCompanies } from './pages/admin/AdminCompanies';
import { AdminReports } from './pages/admin/AdminReports';
import { AdminModerate } from './pages/admin/AdminModerate';
import { NotFoundPage } from './pages/NotFoundPage';
import { RequireAuth } from './components/shared/RequireAuth';

export const router = createBrowserRouter([
  {
    path: '/',
    Component: RootLayout,
    children: [
      { index: true, Component: LandingPage },
      { path: 'jobs', Component: ExploreJobsPage },
      { path: 'workers', Component: ExploreWorkersPage },
      { path: 'auth', Component: AuthPage },
      { path: 'faq', Component: FAQPage },
      { path: 'terms', Component: TermsPage },
      { path: 'privacy', Component: PrivacyPage },
      { path: 'verify-email', Component: VerifyEmailPage },
      { path: 'pending-approval', Component: PendingApprovalPage },
      {
        path: 'worker/dashboard',
        Component: () => (
          <RequireAuth requiredRole="worker">
            <WorkerDashboard />
          </RequireAuth>
        ),
      },
      {
        path: 'worker/profile',
        Component: () => (
          <RequireAuth requiredRole="worker">
            <WorkerProfile />
          </RequireAuth>
        ),
      },
      {
        path: 'worker/applications',
        Component: () => (
          <RequireAuth requiredRole="worker">
            <WorkerApplications />
          </RequireAuth>
        ),
      },
      {
        path: 'worker/edit',
        Component: () => (
          <RequireAuth requiredRole="worker">
            <WorkerEdit />
          </RequireAuth>
        ),
      },
      {
        path: 'worker/cv',
        Component: () => (
          <RequireAuth requiredRole="worker">
            <WorkerCV />
          </RequireAuth>
        ),
      },
      {
        path: 'company/dashboard',
        Component: () => (
          <RequireAuth requiredRole="company">
            <CompanyDashboard />
          </RequireAuth>
        ),
      },
      {
        path: 'company/jobs/new',
        Component: () => (
          <RequireAuth requiredRole="company">
            <CompanyCreateJob />
          </RequireAuth>
        ),
      },
      {
        path: 'company/jobs',
        Component: () => (
          <RequireAuth requiredRole="company">
            <CompanyJobs />
          </RequireAuth>
        ),
      },
      {
        path: 'company/applicants',
        Component: () => (
          <RequireAuth requiredRole="company">
            <CompanyApplicants />
          </RequireAuth>
        ),
      },
      {
        path: 'company/profile',
        Component: () => (
          <RequireAuth requiredRole="company">
            <CompanyProfile />
          </RequireAuth>
        ),
      },
      {
        path: 'admin/dashboard',
        Component: () => (
          <RequireAuth requiredRole="admin">
            <AdminDashboard />
          </RequireAuth>
        ),
      },
      {
        path: 'admin/workers',
        Component: () => (
          <RequireAuth requiredRole="admin">
            <AdminWorkers />
          </RequireAuth>
        ),
      },
      {
        path: 'admin/companies',
        Component: () => (
          <RequireAuth requiredRole="admin">
            <AdminCompanies />
          </RequireAuth>
        ),
      },
      {
        path: 'admin/reports',
        Component: () => (
          <RequireAuth requiredRole="admin">
            <AdminReports />
          </RequireAuth>
        ),
      },
      {
        path: 'admin/moderate',
        Component: () => (
          <RequireAuth requiredRole="admin">
            <AdminModerate />
          </RequireAuth>
        ),
      },
      { path: '*', Component: NotFoundPage },
    ],
  },
]);


