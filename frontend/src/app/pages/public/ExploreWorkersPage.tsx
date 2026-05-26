import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Search, MapPin, Briefcase, ArrowRight, User } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card, CardContent } from '../../components/ui/Card';
import { Input } from '../../components/ui/Input';
import { Select } from '../../components/ui/Select';
import { Badge } from '../../components/ui/Badge';

export function ExploreWorkersPage() {
  const [searchQuery, setSearchQuery] = useState('');

  const workers = [
    {
      id: 1,
      name: 'Maria G.',
      location: 'New York, NY',
      availability: 'Immediately',
      interests: ['Gastronomy', 'Customer Service'],
      bio: 'Friendly and eager to learn. I enjoy working with people and want to start my career in hospitality.',
      joined: '1 week ago',
    },
    {
      id: 2,
      name: 'James T.',
      location: 'Los Angeles, CA',
      availability: 'Within 2 weeks',
      interests: ['Logistics', 'Warehouse'],
      bio: 'Hardworking and reliable. Looking for a stable job where I can grow and learn new skills.',
      joined: '3 days ago',
    },
    {
      id: 3,
      name: 'Sarah K.',
      location: 'Chicago, IL',
      availability: 'Immediately',
      interests: ['Retail', 'Sales'],
      bio: 'Great with customers and love helping people. Ready to start immediately.',
      joined: '2 weeks ago',
    },
    {
      id: 4,
      name: 'Carlos M.',
      location: 'Houston, TX',
      availability: 'Flexible',
      interests: ['Cleaning', 'Maintenance'],
      bio: 'Detail-oriented and take pride in my work. Available for any shift.',
      joined: '5 days ago',
    },
  ];

  return (
    <div className="min-h-screen py-12">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="text-center mb-12">
          <h1 className="text-4xl sm:text-5xl font-bold mb-4">Find Motivated Workers</h1>
          <p className="text-lg text-muted-foreground max-w-2xl mx-auto">
            Connect with people ready to start their career journey with your company
          </p>
        </div>

        {/* Business Path */}
        <div className="grid gap-4 md:grid-cols-3 mb-10">
          <Card className="p-6 text-center" variant="bordered">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent-pink/10">
              <Briefcase className="w-8 h-8 text-accent-pink" />
            </div>
            <h3 className="text-xl font-semibold mb-2">Post your job</h3>
            <p className="text-muted-foreground">
              Create a simple listing that highlights responsibility, pay and training support.
            </p>
          </Card>
          <Card className="p-6 text-center" variant="bordered">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent-purple/10">
              <Search className="w-8 h-8 text-accent-purple" />
            </div>
            <h3 className="text-xl font-semibold mb-2">Review candidates</h3>
            <p className="text-muted-foreground">
              Quickly compare profiles, skills and availability to shortlist the right people.
            </p>
          </Card>
          <Card className="p-6 text-center" variant="bordered">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent/10">
              <User className="w-8 h-8 text-accent" />
            </div>
            <h3 className="text-xl font-semibold mb-2">Hire with confidence</h3>
            <p className="text-muted-foreground">
              Connect, interview and onboard workers who are ready to contribute from day one.
            </p>
          </Card>
        </div>

        {/* Search & Filters */}
        <Card className="p-6 mb-8" variant="bordered">
          <div className="grid md:grid-cols-3 gap-4">
            <div className="md:col-span-2">
              <Input
                type="text"
                placeholder="Search by skills or interests..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="w-full"
              />
            </div>
            <Select defaultValue="">
              <option value="">All Locations</option>
              <option value="ny">New York, NY</option>
              <option value="la">Los Angeles, CA</option>
              <option value="chicago">Chicago, IL</option>
              <option value="houston">Houston, TX</option>
            </Select>
          </div>
        </Card>

        {/* Workers List */}
        <div className="grid md:grid-cols-2 gap-6">
          {workers.map((worker) => (
            <Card key={worker.id} hover className="p-6" variant="bordered">
              <CardContent className="p-0">
                <div className="flex items-start gap-4 mb-4">
                  <div className="w-16 h-16 rounded-full bg-gradient-to-r from-accent-purple to-accent-pink flex items-center justify-center">
                    <User className="w-8 h-8 text-white" />
                  </div>
                  <div className="flex-1">
                    <h3 className="text-xl font-semibold mb-1">{worker.name}</h3>
                    <div className="flex items-center gap-2 text-sm text-muted-foreground mb-2">
                      <MapPin className="w-4 h-4" />
                      {worker.location}
                    </div>
                    <Badge variant="success" className="text-xs">
                      Available: {worker.availability}
                    </Badge>
                  </div>
                </div>

                <p className="text-muted-foreground mb-4">{worker.bio}</p>

                <div className="mb-4">
                  <p className="text-sm font-medium mb-2">Interested in:</p>
                  <div className="flex flex-wrap gap-2">
                    {worker.interests.map((interest) => (
                      <Badge key={interest} variant="purple">
                        {interest}
                      </Badge>
                    ))}
                  </div>
                </div>

                <div className="flex items-center justify-between">
                  <span className="text-sm text-muted-foreground">Joined {worker.joined}</span>
                  <Link to="/auth">
                    <Button variant="gradient" size="md">
                      Contact
                      <ArrowRight className="w-4 h-4" />
                    </Button>
                  </Link>
                </div>
                <p className="text-xs text-center text-muted-foreground mt-3">
                  Sign up to contact workers
                </p>
              </CardContent>
            </Card>
          ))}
        </div>

        {/* Load More */}
        <div className="text-center mt-12">
          <Button variant="outline" size="lg">
            Load More Workers
          </Button>
        </div>
      </div>
    </div>
  );
}


