import { HTMLAttributes, forwardRef } from 'react';
import { clsx } from 'clsx';

interface BadgeProps extends HTMLAttributes<HTMLSpanElement> {
  variant?: 'default' | 'purple' | 'pink' | 'success' | 'warning';
}

export const Badge = forwardRef<HTMLSpanElement, BadgeProps>(
  ({ className, variant = 'default', children, ...props }, ref) => {
    return (
      <span
        ref={ref}
        className={clsx(
          'inline-flex items-center px-3 py-1 rounded-full text-xs font-medium',
          {
            'bg-muted text-muted-foreground': variant === 'default',
            'bg-accent-purple/10 text-accent-purple': variant === 'purple',
            'bg-accent-pink/10 text-accent-pink': variant === 'pink',
            'bg-green-500/10 text-green-400': variant === 'success',
            'bg-yellow-500/10 text-yellow-400': variant === 'warning',
          },
          className
        )}
        {...props}
      >
        {children}
      </span>
    );
  }
);

Badge.displayName = 'Badge';

