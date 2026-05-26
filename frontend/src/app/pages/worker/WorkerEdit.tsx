import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Save, ArrowLeft } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Input } from '../../components/ui/Input';
import { Textarea } from '../../components/ui/Textarea';
import { Select } from '../../components/ui/Select';
import { apiPut } from '../../services/api';
import { toast } from 'sonner';
import { useAuth } from '../../hooks/useAuth';
import { useNavigate } from 'react-router-dom';

export function WorkerEdit() {
  const [formData, setFormData] = useState({
    firstName: 'Maria',
    lastName: 'Garcia',
    cedula: '12345678',
    email: 'maria.garcia@email.com',
    phone: '(555) 123-4567',
    address: '123 Main St',
    location: 'New York, NY',
    age: '23',
    bio: "I'm a friendly and hardworking person looking to start my career in hospitality.",
    availability: 'immediately',
    experience: '',
    coverLetter: '',
    cv: null as File | null,
  });

  const { updateUser } = useAuth();
  const navigate = useNavigate();

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload = {
        name: `${formData.firstName} ${formData.lastName}`,
        worker: {
          firstName: formData.firstName,
          lastName: formData.lastName,
          cedula: formData.cedula,
          phone: formData.phone,
          address: formData.address,
          location: formData.location,
          age: Number(formData.age),
          availability: formData.availability,
          experience: formData.experience,
          coverLetter: formData.coverLetter,
        },
      };

      const res = await apiPut<{ user: any }>('/auth/profile', payload);
      if (res?.user) {
        updateUser(res.user);
        toast.success('Profile updated');
        navigate('/worker/profile');
      } else {
        toast.error('Failed to update profile');
      }
    } catch (err) {
      toast.error((err as Error).message || 'Failed to update profile');
    }
  };

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="mb-8">
          <Link to="/worker/profile" className="inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-accent transition-colors mb-4">
            <ArrowLeft className="w-4 h-4" />
            Back to Profile
          </Link>
          <h1 className="text-3xl font-bold">Edit Profile</h1>
          <p className="text-muted-foreground mt-2">
            Keep your information up to date to get better job matches
          </p>
        </div>

        <form onSubmit={handleSubmit} className="space-y-8">
          <Card className="p-6" variant="bordered">
            <h2 className="text-xl font-semibold mb-6">Basic Information</h2>
            <div className="grid sm:grid-cols-2 gap-4">
              <Input
                label="First Name"
                value={formData.firstName}
                onChange={(e) => setFormData({ ...formData, firstName: e.target.value })}
                required
              />
              <Input
                label="Last Name"
                value={formData.lastName}
                onChange={(e) => setFormData({ ...formData, lastName: e.target.value })}
                required
              />
              <Input
                label="Cédula"
                value={formData.cedula}
                onChange={(e) => setFormData({ ...formData, cedula: e.target.value })}
                required
              />
              <Input
                type="number"
                label="Age"
                value={formData.age}
                onChange={(e) => setFormData({ ...formData, age: e.target.value })}
                required
              />
              <Input
                type="email"
                label="Email"
                value={formData.email}
                onChange={(e) => setFormData({ ...formData, email: e.target.value })}
                required
              />
              <Input
                type="tel"
                label="Phone Number"
                value={formData.phone}
                onChange={(e) => setFormData({ ...formData, phone: e.target.value })}
                required
              />
              <Input
                label="Address"
                value={formData.address}
                onChange={(e) => setFormData({ ...formData, address: e.target.value })}
                required
              />
              <Input
                label="Localidad"
                value={formData.location}
                onChange={(e) => setFormData({ ...formData, location: e.target.value })}
                placeholder="City, Neighborhood"
                required
              />
            </div>
          </Card>

          <Card className="p-6" variant="bordered">
            <h2 className="text-xl font-semibold mb-6">About Me</h2>
            <Textarea
              label="Tell companies about yourself"
              value={formData.bio}
              onChange={(e) => setFormData({ ...formData, bio: e.target.value })}
              rows={6}
              placeholder="Share a bit about yourself, your strengths, and what you're looking for..."
              helperText="This helps companies understand who you are"
            />
          </Card>

          <Card className="p-6" variant="bordered">
            <h2 className="text-xl font-semibold mb-6">Work Preferences</h2>
            <div className="space-y-4">
              <Select
                label="Availability"
                value={formData.availability}
                onChange={(e) => setFormData({ ...formData, availability: e.target.value })}
              >
                <option value="immediately">Immediately</option>
                <option value="1-week">Within 1 week</option>
                <option value="2-weeks">Within 2 weeks</option>
                <option value="1-month">Within 1 month</option>
                <option value="flexible">Flexible</option>
              </Select>

              <Textarea
                label="Previous Experience (optional)"
                value={formData.experience}
                onChange={(e) => setFormData({ ...formData, experience: e.target.value })}
                rows={4}
                placeholder="Any internships, volunteer work, or training you want employers to know"
              />

              <Input
                label="CV PDF (optional)"
                type="file"
                accept="application/pdf"
                onChange={(e) => setFormData({ ...formData, cv: e.target.files?.[0] ?? null })}
              />

              <Textarea
                label="Cover Letter (optional)"
                value={formData.coverLetter}
                onChange={(e) => setFormData({ ...formData, coverLetter: e.target.value })}
                rows={4}
                placeholder="Tell companies why you are interested in this type of work"
              />
            </div>
          </Card>

          <div className="flex flex-col sm:flex-row gap-4">
            <Button type="submit" variant="gradient" size="lg" className="flex-1">
              <Save className="w-5 h-5" />
              Save Changes
            </Button>
            <Link to="/worker/profile" className="flex-1">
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


