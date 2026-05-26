import { FileText } from 'lucide-react';
import { Card } from '../../components/ui/Card';

export function TermsPage() {
  return (
    <div className="min-h-screen py-12">
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="text-center mb-12">
          <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
            <FileText className="w-8 h-8 text-white" />
          </div>
          <h1 className="text-4xl sm:text-5xl font-bold mb-4">Terms of Service</h1>
          <p className="text-muted-foreground">Last updated: May 18, 2026</p>
        </div>

        <Card className="p-8" variant="bordered">
          <div className="prose prose-invert max-w-none space-y-8">
            <section>
              <h2 className="text-2xl font-semibold mb-4">1. Acceptance of Terms</h2>
              <p className="text-muted-foreground leading-relaxed">
                By accessing and using FirstWork, you accept and agree to be bound by these Terms of Service.
                If you do not agree to these terms, please do not use our platform.
              </p>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">2. User Accounts</h2>
              <p className="text-muted-foreground leading-relaxed mb-4">
                You are responsible for maintaining the confidentiality of your account credentials and for all
                activities that occur under your account. You must:
              </p>
              <ul className="list-disc list-inside text-muted-foreground space-y-2 ml-4">
                <li>Provide accurate and complete information</li>
                <li>Update your information to keep it current</li>
                <li>Not share your account with others</li>
                <li>Notify us immediately of any unauthorized access</li>
              </ul>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">3. Account Approval</h2>
              <p className="text-muted-foreground leading-relaxed">
                All accounts are subject to approval by our team. We reserve the right to reject or suspend
                accounts that do not meet our verification standards or violate our policies.
              </p>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">4. Prohibited Conduct</h2>
              <p className="text-muted-foreground leading-relaxed mb-4">
                You agree not to:
              </p>
              <ul className="list-disc list-inside text-muted-foreground space-y-2 ml-4">
                <li>Post false or misleading information</li>
                <li>Harass, abuse, or harm other users</li>
                <li>Violate any applicable laws or regulations</li>
                <li>Attempt to scrape or collect data from the platform</li>
                <li>Circumvent our verification or approval processes</li>
              </ul>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">5. Job Postings</h2>
              <p className="text-muted-foreground leading-relaxed">
                Companies posting jobs must ensure all listings are accurate, legal, and comply with employment
                laws. We reserve the right to remove any job posting that violates our policies.
              </p>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">6. Limitation of Liability</h2>
              <p className="text-muted-foreground leading-relaxed">
                FirstWork is a platform that connects workers and companies. We are not responsible for the
                hiring decisions, employment relationships, or any disputes between users. We do not guarantee
                job placement or hiring outcomes.
              </p>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">7. Termination</h2>
              <p className="text-muted-foreground leading-relaxed">
                We reserve the right to suspend or terminate accounts that violate these terms or for any
                other reason at our discretion, with or without notice.
              </p>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">8. Changes to Terms</h2>
              <p className="text-muted-foreground leading-relaxed">
                We may update these terms from time to time. Continued use of the platform after changes
                constitutes acceptance of the modified terms.
              </p>
            </section>

            <section>
              <h2 className="text-2xl font-semibold mb-4">9. Contact</h2>
              <p className="text-muted-foreground leading-relaxed">
                If you have questions about these Terms of Service, please contact us at{' '}
                <a href="mailto:legal@firstwork.com" className="text-accent hover:underline">
                  legal@firstwork.com
                </a>
              </p>
            </section>
          </div>
        </Card>
      </div>
    </div>
  );
}

