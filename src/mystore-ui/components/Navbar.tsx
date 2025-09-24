"use client";
import React from 'react';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import clsx from 'clsx';
import { ShoppingBagIcon, CubeIcon, UserCircleIcon } from '@heroicons/react/24/outline';

const NavLink: React.FC<{ href: string; children: React.ReactNode; icon?: React.ReactNode }> = ({ href, children, icon }) => {
  const pathname = usePathname();
  const active = pathname === href;
  return (
    <Link
      href={href}
      className={clsx(
        'inline-flex items-center gap-1 rounded-md px-3 py-2 text-sm font-medium transition-colors',
        active ? 'bg-blue-600 text-white' : 'text-slate-600 hover:text-slate-900 hover:bg-slate-100 dark:text-slate-300 dark:hover:text-white dark:hover:bg-slate-800'
      )}
    >
      {icon}
      {children}
    </Link>
  );
};

export const Navbar: React.FC = () => {
  return (
    <header className="sticky top-0 z-40 w-full border-b border-slate-200 dark:border-slate-800 bg-white/80 dark:bg-slate-950/80 backdrop-blur bg-gradient-to-r from-gray-300 to-red-300 p-8 text-white">
      <div className="mx-auto max-w-7xl px-4 sm:px-6 lg:px-8 flex h-14 items-center justify-between">
        <div className="flex items-center gap-6">
          <Link href="/" className="text-base font-semibold tracking-tight text-slate-800 dark:text-slate-100 flex items-center gap-2">
            <ShoppingBagIcon className="h-6 w-6 text-blue-600" />
            <span>Apna Bazaar</span>
          </Link>
          <nav className="hidden md:flex items-center gap-2">
            <NavLink href="/categories" icon={<CubeIcon className="h-4 w-4" />}>Product Categories</NavLink>
            <NavLink href="/products" icon={<ShoppingBagIcon className="h-4 w-4" />}>Products</NavLink>
          </nav>
        </div>
        <div className="flex items-center gap-3">
          <NavLink href="/login" icon={<UserCircleIcon className="h-4 w-4" />}>Login</NavLink>
        </div>
      </div>
    </header>
  );
};
