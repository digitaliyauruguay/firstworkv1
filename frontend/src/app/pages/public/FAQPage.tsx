import { HelpCircle } from 'lucide-react';
import { Card } from '../../components/ui/Card';

export function FAQPage() {
  const faqs = [
    {
      question: 'Can I use FirstWork as both a worker and an employer?',
      answer: 'Yes. FirstWork supports both job seekers looking for their first role and businesses hiring entry-level workers in hospitality, retail, logistics, delivery, cleaning and other industries.',
    },
    {
      question: 'Do workers need experience to apply?',
      answer: 'No. Many jobs on FirstWork are entry-level and designed for people starting their careers. Workers can highlight their availability, interests and willingness to learn instead of a formal resume.',
    },
    {
      question: 'How do businesses post a job?',
      answer: 'Companies can create a job listing through the Find Workers page, add role details, hours, pay and training information, then publish it for candidates to see.',
    },
    {
      question: 'Is there a fee to hire workers?',
      answer: 'Workers can use the platform for free. Businesses may pay a fee to post jobs and contact candidates, depending on the package selected.',
    },
    {
      question: 'How are worker profiles approved?',
      answer: 'We review and approve new accounts quickly, usually within 1-2 business days, to keep our marketplace safe for both workers and businesses.',
    },
    {
      question: 'Can I apply to multiple jobs at once?',
      answer: 'Yes. Workers are encouraged to apply to several relevant listings to increase their chance of finding the right opportunity.',
    },
    {
      question: 'What should businesses do after receiving applications?',
      answer: 'Review candidate profiles, reach out to the most promising workers, and follow up quickly to keep the hiring process moving.',
    },
    {
      question: 'How do businesses verify workers?',
      answer: 'Worker profiles include skills, location and availability. Employers can use these details to find candidates that fit their needs, and many roles include on-the-job training.',
    },
    {
      question: 'How do I update my profile or job listing?',
      answer: 'Workers can edit their profile information, and businesses can update job postings as needed through their dashboard once logged in.',
    },
    {
      question: 'Where can I get help if I have a question?',
      answer: 'If you need support, reach out to our team at support@firstwork.com. We can help workers and businesses with account, listing and application questions.',
    },
  ];

  return (
    <div className="min-h-screen py-12">
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="text-center mb-12">
          <div className="w-16 h-16 mx-auto mb-6 rounded-2xl bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
            <HelpCircle className="w-8 h-8 text-white" />
          </div>
          <h1 className="text-4xl sm:text-5xl font-bold mb-4">Frequently Asked Questions</h1>
          <p className="text-lg text-muted-foreground">
            Everything you need to know about FirstWork
          </p>
        </div>

        <div className="space-y-6">
          {faqs.map((faq, index) => (
            <Card key={index} className="p-6" variant="bordered">
              <h3 className="text-xl font-semibold mb-3">{faq.question}</h3>
              <p className="text-muted-foreground leading-relaxed">{faq.answer}</p>
            </Card>
          ))}
        </div>

        <div className="mt-12 text-center">
          <Card className="p-8" variant="bordered">
            <h3 className="text-2xl font-semibold mb-3">Still have questions?</h3>
            <p className="text-muted-foreground mb-6">
              We're here to help. Reach out to our support team.
            </p>
            <a
              href="mailto:support@firstwork.com"
              className="text-accent hover:underline"
            >
              support@firstwork.com
            </a>
          </Card>
        </div>
      </div>
    </div>
  );
}

