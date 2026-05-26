import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Upload, FileText, Trash2, Download, ArrowLeft, CheckCircle2 } from 'lucide-react';
import { Button } from '../../components/ui/Button';
import { Card } from '../../components/ui/Card';

export function WorkerCV() {
  const [hasCV, setHasCV] = useState(true);

  return (
    <div className="min-h-screen py-8">
      <div className="max-w-3xl mx-auto px-4 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <Link to="/worker/profile" className="inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-accent transition-colors mb-4">
            <ArrowLeft className="w-4 h-4" />
            Back to Profile
          </Link>
          <h1 className="text-3xl font-bold">Resume / CV</h1>
          <p className="text-muted-foreground mt-2">
            Upload your resume to share with companies
          </p>
        </div>

        {/* Info Card */}
        <Card className="p-6 mb-8 bg-accent-purple/5 border-accent-purple" variant="bordered">
          <div className="flex items-start gap-4">
            <CheckCircle2 className="w-6 h-6 text-accent-purple flex-shrink-0 mt-1" />
            <div>
              <h3 className="font-semibold mb-1">Resume is optional</h3>
              <p className="text-sm text-muted-foreground">
                You don't need a formal resume to apply for jobs. Your profile information
                is enough to get started. However, uploading a resume can help you stand out.
              </p>
            </div>
          </div>
        </Card>

        {hasCV ? (
          /* Current CV */
          <Card className="p-6 mb-6" variant="bordered">
            <h2 className="text-xl font-semibold mb-6">Your Current Resume</h2>
            <div className="flex items-center gap-4 p-6 rounded-xl bg-muted">
              <FileText className="w-12 h-12 text-accent-purple" />
              <div className="flex-1">
                <p className="font-semibold mb-1">Maria_Garcia_Resume.pdf</p>
                <p className="text-sm text-muted-foreground">Uploaded 1 week ago • 245 KB</p>
              </div>
              <div className="flex gap-2">
                <Button variant="outline" size="sm">
                  <Download className="w-4 h-4" />
                  Download
                </Button>
                <Button variant="outline" size="sm" onClick={() => setHasCV(false)}>
                  <Trash2 className="w-4 h-4" />
                </Button>
              </div>
            </div>
          </Card>
        ) : null}

        {/* Upload New CV */}
        <Card className="p-6" variant="bordered">
          <h2 className="text-xl font-semibold mb-6">
            {hasCV ? 'Replace Resume' : 'Upload Resume'}
          </h2>

          <div className="border-2 border-dashed border-border rounded-xl p-12 text-center hover:border-accent transition-colors cursor-pointer">
            <Upload className="w-12 h-12 mx-auto mb-4 text-muted-foreground" />
            <h3 className="font-semibold mb-2">
              Click to upload or drag and drop
            </h3>
            <p className="text-sm text-muted-foreground mb-4">
              PDF, DOC, or DOCX (max 5MB)
            </p>
            <Button variant="gradient" size="lg">
              Choose File
            </Button>
          </div>

          <div className="mt-6 p-4 rounded-lg bg-muted">
            <h4 className="font-semibold mb-2 text-sm">Tips for a good resume:</h4>
            <ul className="space-y-1 text-sm text-muted-foreground">
              <li>• Keep it simple and easy to read</li>
              <li>• Include your contact information</li>
              <li>• Highlight any skills or experiences you have</li>
              <li>• Don't worry if it's your first resume</li>
            </ul>
          </div>
        </Card>

        {/* Actions */}
        <div className="mt-6 flex gap-4">
          <Link to="/worker/profile" className="flex-1">
            <Button variant="outline" size="lg" fullWidth>
              Done
            </Button>
          </Link>
        </div>
      </div>
    </div>
  );
}


