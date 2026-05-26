import { useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { useTranslation } from '../../../hooks/useTranslation';
import { MapPin, DollarSign, Clock, ArrowRight, CheckCircle2, Briefcase } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';
import { Input } from '../../components/ui/Input';
import { Select } from '../../components/ui/Select';
import { Badge } from '../../components/ui/Badge';

const jobsData = [
  {
    id: 1,
    title: 'Kitchen Assistant',
    company: 'Sunshine Café',
    location: 'New York, NY',
    type: 'Full-time',
    salary: '$15/hr',
    category: 'Gastronomy',
    schedule: 'Morning',
    modality: 'On-site',
    description: 'Help our kitchen team prepare meals. Training provided. No experience needed.',
    posted: '2 days ago',
  },
  {
    id: 2,
    title: 'Warehouse Worker',
    company: 'QuickShip Logistics',
    location: 'Los Angeles, CA',
    type: 'Part-time',
    salary: '$16/hr',
    category: 'Logistics',
    schedule: 'Afternoon',
    modality: 'On-site',
    description: 'Organize packages and prepare shipments. Flexible hours available.',
    posted: '1 day ago',
  },
  {
    id: 3,
    title: 'Retail Associate',
    company: 'FreshMart',
    location: 'Chicago, IL',
    type: 'Full-time',
    salary: '$14/hr',
    category: 'Retail',
    schedule: 'Evening',
    modality: 'On-site',
    description: 'Help customers and stock shelves. Friendly team environment.',
    posted: '3 days ago',
  },
  {
    id: 4,
    title: 'Cleaning Specialist',
    company: 'CleanPro Services',
    location: 'Houston, TX',
    type: 'Full-time',
    salary: '$15/hr',
    category: 'Cleaning',
    schedule: 'Flexible',
    modality: 'On-site',
    description: 'Clean commercial spaces. All supplies provided. Training included.',
    posted: '1 day ago',
  },
  {
    id: 5,
    title: 'Delivery Driver',
    company: 'FastFood Express',
    location: 'Miami, FL',
    type: 'Part-time',
    salary: '$12/hr + tips',
    category: 'Delivery',
    schedule: 'Morning',
    modality: 'On-site',
    description: 'Deliver food to customers. Must have valid driver\'s license.',
    posted: '4 hours ago',
  },
  {
    id: 6,
    title: 'Customer Service Rep',
    company: 'TechSupport Inc',
    location: 'Phoenix, AZ',
    type: 'Full-time',
    salary: '$16/hr',
    category: 'Customer Service',
    schedule: 'Afternoon',
    modality: 'Hybrid',
    description: 'Answer customer questions via phone and chat. Full training provided.',
    posted: '2 days ago',
  },
];

export function ExploreJobsPage() {
  const { t } = useTranslation();
  const [searchQuery, setSearchQuery] = useState('');
  const [locationFilter, setLocationFilter] = useState('');
  const [categoryFilter, setCategoryFilter] = useState('');
  const [salaryFilter, setSalaryFilter] = useState('');
  const [scheduleFilter, setScheduleFilter] = useState('');
  const [modalityFilter, setModalityFilter] = useState('');

  const filteredJobs = useMemo(
    () => jobsData.filter((job) => {
      const matchesKeyword = [job.title, job.company, job.description, job.category]
        .join(' ')
        .toLowerCase()
        .includes(searchQuery.toLowerCase());

      const matchesLocation = locationFilter
        ? job.location.toLowerCase().includes(locationFilter.toLowerCase())
        : true;

      const matchesCategory = categoryFilter ? job.category === categoryFilter : true;
      const matchesSalary = salaryFilter
        ? (salaryFilter === '<15' && job.salary.includes('$1')) ||
          (salaryFilter === '15-16' && job.salary.includes('$16')) ||
          (salaryFilter === '>16' && !job.salary.includes('$12') && !job.salary.includes('$14'))
        : true;
      const matchesSchedule = scheduleFilter ? job.schedule === scheduleFilter : true;
      const matchesModality = modalityFilter ? job.modality === modalityFilter : true;

      return matchesKeyword && matchesLocation && matchesCategory && matchesSalary && matchesSchedule && matchesModality;
    }),
    [searchQuery, locationFilter, categoryFilter, salaryFilter, scheduleFilter, modalityFilter]
  );

  return (
    <div className="min-h-screen py-12">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="text-center mb-12">
          <h1 className="text-4xl sm:text-5xl font-bold mb-4">{t('jobs.title')}</h1>
          <p className="text-lg text-muted-foreground max-w-2xl mx-auto">
            {t('jobs.subtitle')}
          </p>
        </div>

        <div className="grid gap-4 md:grid-cols-3 mb-10">
          <Card className="p-6 text-center" variant="bordered">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent-purple/10">
              <CheckCircle2 className="w-8 h-8 text-accent-purple" />
            </div>
            <h3 className="text-xl font-semibold mb-2">{t('jobs.card1Title')}</h3>
            <p className="text-muted-foreground">
              {t('jobs.card1Description')}
            </p>
          </Card>
          <Card className="p-6 text-center" variant="bordered">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent-pink/10">
              <Briefcase className="w-8 h-8 text-accent-pink" />
            </div>
            <h3 className="text-xl font-semibold mb-2">{t('jobs.card2Title')}</h3>
            <p className="text-muted-foreground">
              {t('jobs.card2Description')}
            </p>
          </Card>
          <Card className="p-6 text-center" variant="bordered">
            <div className="mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-2xl bg-accent/10">
              <ArrowRight className="w-8 h-8 text-accent" />
            </div>
            <h3 className="text-xl font-semibold mb-2">{t('jobs.card3Title')}</h3>
            <p className="text-muted-foreground">
              {t('jobs.card3Description')}
            </p>
          </Card>
        </div>

        <Card className="p-6 mb-8" variant="bordered">
          <div className="grid gap-4 lg:grid-cols-6">
            <div className="lg:col-span-2">
              <Input
                type="text"
                placeholder={t('jobs.searchJobsPlaceholder')}
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="w-full"
              />
            </div>
            <Select
              value={locationFilter}
              onChange={(e) => setLocationFilter(e.target.value)}
            >
              <option value="">{t('jobs.filters.allLocations')}</option>
              <option value="New York, NY">New York, NY</option>
              <option value="Los Angeles, CA">Los Angeles, CA</option>
              <option value="Chicago, IL">Chicago, IL</option>
              <option value="Houston, TX">Houston, TX</option>
              <option value="Miami, FL">Miami, FL</option>
              <option value="Phoenix, AZ">Phoenix, AZ</option>
            </Select>
            <Select
              value={categoryFilter}
              onChange={(e) => setCategoryFilter(e.target.value)}
            >
              <option value="">{t('jobs.filters.allCategories')}</option>
              <option value="Gastronomy">Gastronomy</option>
              <option value="Logistics">Logistics</option>
              <option value="Retail">Retail</option>
              <option value="Cleaning">Cleaning</option>
              <option value="Delivery">Delivery</option>
              <option value="Customer Service">Customer Service</option>
            </Select>
            <Select
              value={scheduleFilter}
              onChange={(e) => setScheduleFilter(e.target.value)}
            >
              <option value="">{t('jobs.filters.anySchedule')}</option>
              <option value="Morning">Morning</option>
              <option value="Afternoon">Afternoon</option>
              <option value="Evening">Evening</option>
              <option value="Flexible">Flexible</option>
            </Select>
            <Select
              value={modalityFilter}
              onChange={(e) => setModalityFilter(e.target.value)}
            >
              <option value="">{t('jobs.filters.anyModality')}</option>
              <option value="On-site">On-site</option>
              <option value="Hybrid">Hybrid</option>
              <option value="Remote">Remote</option>
            </Select>
          </div>
        </Card>

        <div className="mb-10 flex flex-wrap items-center justify-between gap-4">
          <div>
            <h2 className="text-2xl font-semibold">{t('jobs.popularCategories.title')}</h2>
            <p className="text-muted-foreground">{t('jobs.popularCategories.subtitle')}</p>
          </div>
        </div>
        <div className="flex flex-wrap gap-3 mb-10">
          {['Gastronomy', 'Cleaning', 'Logistics', 'Warehouse', 'Retail', 'Construction', 'Customer Service', 'Delivery'].map((category) => (
            <Button key={category} variant="outline" size="sm" onClick={() => setCategoryFilter(category)}>
              {category}
            </Button>
          ))}
        </div>

        <div className="space-y-6">
          {filteredJobs.map((job) => (
            <Card key={job.id} hover className="p-6" variant="bordered">
              <div className="flex flex-col lg:flex-row lg:items-start lg:justify-between gap-6">
                <div className="flex-1">
                  <div className="flex items-start justify-between mb-3">
                    <div>
                      <h3 className="text-2xl font-semibold mb-1">{job.title}</h3>
                      <p className="text-lg text-muted-foreground">{job.company}</p>
                    </div>
                  </div>

                  <div className="flex flex-wrap gap-2 mb-4">
                    <Badge variant="purple">{job.category}</Badge>
                    <Badge variant="default">{job.type}</Badge>
                    <Badge variant="default">{job.schedule}</Badge>
                    <Badge variant="default">{job.modality}</Badge>
                    <div className="flex items-center gap-1.5 text-sm text-muted-foreground">
                      <DollarSign className="w-4 h-4" />
                      {job.salary}
                    </div>
                    <div className="flex items-center gap-1.5 text-sm text-muted-foreground">
                      <MapPin className="w-4 h-4" />
                      {job.location}
                    </div>
                  </div>

                  <p className="text-muted-foreground mb-4">{job.description}</p>

                  <div className="flex items-center gap-2 text-sm text-muted-foreground">
                    <Clock className="w-4 h-4" />
                    Posted {job.posted}
                  </div>
                </div>

                <div className="lg:min-w-[200px]">
                  <Link to="/auth">
                    <Button variant="gradient" size="lg" fullWidth>
                      {t('jobs.applyNow')}
                      <ArrowRight className="w-4 h-4" />
                    </Button>
                  </Link>
                  <p className="text-xs text-center text-muted-foreground mt-3">
                    {t('jobs.signUpToApply')}
                  </p>
                </div>
              </div>
            </Card>
          ))}

          {filteredJobs.length === 0 && (
            <Card className="p-6 text-center" variant="bordered">
              <p className="text-muted-foreground">{t('jobs.noJobsFound')}</p>
            </Card>
          )}
        </div>

        <div className="text-center mt-12">
          <Button variant="outline" size="lg">
            {t('jobs.loadMore')}
          </Button>
        </div>
      </div>
    </div>
  );
}


