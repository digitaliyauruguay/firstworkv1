import { Link } from 'react-router-dom';
import { User, MapPin, Phone, Mail, Briefcase, Edit, FileText } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card, CardHeader, CardContent } from '../../components/ui/Card';
import { Badge } from '../../components/ui/Badge';

export function WorkerProfile() {
  return (
    <div className="min-h-screen py-8">
      <div className="max-w-4xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="flex items-center justify-between mb-8">
          <h1 className="text-3xl font-bold">My Profile</h1>
          <Link to="/worker/edit">
            <Button variant="gradient" size="md">
              <Edit className="w-4 h-4" />
              Edit Profile
            </Button>
          </Link>
        </div>

        {/* Profile Card */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <div className="flex flex-col sm:flex-row items-start sm:items-center gap-6">
              <div className="w-24 h-24 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center flex-shrink-0">
                <User className="w-12 h-12 text-white" />
              </div>
              <div className="flex-1">
                <h2 className="text-2xl font-bold mb-2">Maria Garcia</h2>
                <div className="space-y-2">
                  <div className="flex items-center gap-2 text-muted-foreground">
                    <MapPin className="w-4 h-4" />
                    <span>New York, NY</span>
                  </div>
                  <div className="flex items-center gap-2 text-muted-foreground">
                    <Mail className="w-4 h-4" />
                    <span>maria.garcia@email.com</span>
                  </div>
                  <div className="flex items-center gap-2 text-muted-foreground">
                    <Phone className="w-4 h-4" />
                    <span>(555) 123-4567</span>
                  </div>
                </div>
              </div>
              <Badge variant="success" className="text-sm px-4 py-2">
                Available Immediately
              </Badge>
            </div>
          </CardHeader>
        </Card>

        {/* About */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <h3 className="text-xl font-semibold">About Me</h3>
          </CardHeader>
          <CardContent>
            <p className="text-muted-foreground leading-relaxed">
              I'm a friendly and hardworking person looking to start my career in hospitality.
              I'm eager to learn new skills and work with a great team. I have excellent communication
              skills and enjoy helping people. I'm available for full-time work and can start immediately.
            </p>
          </CardContent>
        </Card>

        {/* Interests */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <h3 className="text-xl font-semibold">Job Interests</h3>
          </CardHeader>
          <CardContent>
            <div className="flex flex-wrap gap-3">
              <Badge variant="purple" className="text-sm px-4 py-2">Gastronomy</Badge>
              <Badge variant="purple" className="text-sm px-4 py-2">Customer Service</Badge>
              <Badge variant="purple" className="text-sm px-4 py-2">Retail</Badge>
              <Badge variant="purple" className="text-sm px-4 py-2">Cleaning</Badge>
            </div>
          </CardContent>
        </Card>

        {/* Work Preferences */}
        <Card className="mb-8" variant="bordered">
          <CardHeader>
            <h3 className="text-xl font-semibold">Work Preferences</h3>
          </CardHeader>
          <CardContent>
            <div className="grid sm:grid-cols-2 gap-6">
              <div>
                <p className="text-sm text-muted-foreground mb-2">Job Type</p>
                <p className="font-medium">Full-time, Part-time</p>
              </div>
              <div>
                <p className="text-sm text-muted-foreground mb-2">Preferred Shifts</p>
                <p className="font-medium">Morning, Afternoon</p>
              </div>
              <div>
                <p className="text-sm text-muted-foreground mb-2">Expected Salary</p>
                <p className="font-medium">$14-16 per hour</p>
              </div>
              <div>
                <p className="text-sm text-muted-foreground mb-2">Availability</p>
                <p className="font-medium">Immediately</p>
              </div>
            </div>
          </CardContent>
        </Card>

        {/* Resume */}
        <Card variant="bordered">
          <CardHeader>
            <div className="flex items-center justify-between">
              <h3 className="text-xl font-semibold">Resume / CV</h3>
              <Link to="/worker/cv">
                <Button variant="outline" size="sm">
                  <FileText className="w-4 h-4" />
                  Manage Files
                </Button>
              </Link>
            </div>
          </CardHeader>
          <CardContent>
            <div className="flex items-center gap-4 p-4 rounded-lg bg-muted">
              <FileText className="w-8 h-8 text-accent-purple" />
              <div className="flex-1">
                <p className="font-medium">Maria_Garcia_Resume.pdf</p>
                <p className="text-sm text-muted-foreground">Uploaded 1 week ago</p>
              </div>
              <Button variant="ghost" size="sm">
                View
              </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
}


