import { useState } from 'react';
import { Link } from 'react-router-dom';
import { ArrowLeft, Save } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Input } from '../../components/ui/Input';
import { Textarea } from '../../components/ui/textarea';
import { Select } from '../../components/ui/Select';
import { apiPost } from '../../services/api';
import { toast } from 'sonner';
import { useNavigate } from 'react-router-dom';

export function CompanyCreateJob() {
  const [formData, setFormData] = useState({
    title: '',
    category: '',
    location: '',
    jobType: 'full-time',
    salary: '',
    schedule: 'morning',
    modality: 'on-site',
    description: '',
    requirements: '',
    benefits: '',
  });

  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await apiPost('/jobs', formData);
      toast.success('Job submitted for review');
      navigate('/company/dashboard');
    } catch (err) {
      toast.error((err as Error).message || 'Failed to submit job');
    }
  };

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="mb-8">
          <Link to="/company/dashboard" className="inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-accent transition-colors mb-4">
            <ArrowLeft className="w-4 h-4" />
            Back to Dashboard
          </Link>
          <h1 className="text-3xl font-bold">Post a New Job</h1>
          <p className="text-muted-foreground mt-2">
            Create a job listing to find motivated workers
          </p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-8">
          <Card className="p-6" variant="bordered">
            <h2 className="text-xl font-semibold mb-6">Job Details</h2>
            <div className="space-y-4">
              <Input
                label="Job Title"
                value={formData.title}
                onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                placeholder="e.g., Kitchen Assistant, Warehouse Worker"
                required
              />

              <div className="grid sm:grid-cols-2 gap-4">
                <Select
                  label="Category"
                  value={formData.category}
                  onChange={(e) => setFormData({ ...formData, category: e.target.value })}
                  required
                >
                  <option value="">Select a category</option>
                  <option value="gastronomy">Gastronomy</option>
                  <option value="cleaning">Cleaning</option>
                  <option value="logistics">Logistics</option>
                  <option value="warehouse">Warehouse</option>
                  <option value="retail">Retail</option>
                  <option value="construction">Construction</option>
                  <option value="customer-service">Customer Service</option>
                  <option value="delivery">Delivery</option>
                  <option value="sales">Sales</option>
                  <option value="maintenance">Maintenance</option>
                  <option value="other">Other</option>
                </Select>

                <Input
                  label="Location"
                  value={formData.location}
                  onChange={(e) => setFormData({ ...formData, location: e.target.value })}
                  placeholder="City, State or Remote"
                  required
                />
              </div>

              <div className="grid sm:grid-cols-3 gap-4">
                <Select
                  label="Job Type"
                  value={formData.jobType}
                  onChange={(e) => setFormData({ ...formData, jobType: e.target.value })}
                  required
                >
                  <option value="full-time">Full-time</option>
                  <option value="part-time">Part-time</option>
                  <option value="temporary">Temporary</option>
                  <option value="contract">Contract</option>
                </Select>

                <Select
                  label="Schedule"
                  value={formData.schedule}
                  onChange={(e) => setFormData({ ...formData, schedule: e.target.value })}
                  required
                >
                  <option value="morning">Morning</option>
                  <option value="afternoon">Afternoon</option>
                  <option value="evening">Evening</option>
                  <option value="flexible">Flexible</option>
                </Select>

                <Select
                  label="Modality"
                  value={formData.modality}
                  onChange={(e) => setFormData({ ...formData, modality: e.target.value })}
                  required
                >
                  <option value="on-site">On-site</option>
                  <option value="hybrid">Hybrid</option>
                  <option value="remote">Remote</option>
                </Select>
              </div>

              <Input
                label="Salary / Pay"
                value={formData.salary}
                onChange={(e) => setFormData({ ...formData, salary: e.target.value })}
                placeholder="e.g., $15/hr or $30,000/year"
                helperText="Be transparent about compensation"
                required
              />
            </div>
          </Card>

          <Card className="p-6" variant="bordered">
            <h2 className="text-xl font-semibold mb-6">Description</h2>
            <div className="space-y-4">
              <Textarea
                label="Job Description"
                value={formData.description}
                onChange={(e) => setFormData({ ...formData, description: e.target.value })}
                rows={6}
                placeholder="Describe what the worker will be doing..."
                helperText="Keep it simple and clear"
                required
              />

              <Textarea
                label="Requirements"
                value={formData.requirements}
                onChange={(e) => setFormData({ ...formData, requirements: e.target.value })}
                rows={4}
                placeholder="What qualities or skills would be helpful? (Remember, no experience required)"
                helperText="Focus on attitude and willingness to learn"
              />

              <Textarea
                label="Benefits"
                value={formData.benefits}
                onChange={(e) => setFormData({ ...formData, benefits: e.target.value })}
                rows={4}
                placeholder="Training, benefits, growth opportunities, flexible hours, etc."
                helperText="What makes this a great opportunity?"
              />
            </div>
          </Card>

          <Card className="p-6 bg-accent-purple/5 border-accent-purple" variant="bordered">
            <h3 className="font-semibold mb-2">Before you post</h3>
            <ul className="space-y-2 text-sm text-muted-foreground">
              <li>• Your job will be reviewed by our team within 24 hours</li>
              <li>• Make sure all information is accurate and complete</li>
              <li>• Remember, this platform is for entry-level positions</li>
              <li>• You'll be notified when your job is approved</li>
            </ul>
          </Card>

          <div className="flex flex-col sm:flex-row gap-4">
            <Button type="submit" variant="gradient" size="lg" className="flex-1">
              <Save className="w-5 h-5" />
              Submit for Review
            </Button>
            <Link to="/company/dashboard" className="flex-1">
              <Button type="button" variant="outline" size="lg" fullWidth>
                Cancel
              </Button>
            </Link>
          </div>
        </form>
      </div>
    </div>
  );
}


