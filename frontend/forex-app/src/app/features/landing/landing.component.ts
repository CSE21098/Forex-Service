import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-landing',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './landing.component.html',
  styleUrl: './landing.component.css'
})
export class LandingComponent {
  features = [
    { icon: '⚡', title: 'Live Rates', desc: 'Real-time exchange rates for 7 major currencies updated daily.' },
    { icon: '🔒', title: 'Secure Transfers', desc: 'AES-256 encrypted transactions with full audit trail.' },
    { icon: '📊', title: 'Analytics', desc: 'Track your transfer history with charts and PDF receipts.' },
    { icon: '💸', title: 'Low Fees', desc: 'Transparent 1.5% fee — no hidden charges, ever.' }
  ];

  steps = [
    { num: '1', title: 'Create Account', desc: 'Register in seconds with just your name and email.' },
    { num: '2', title: 'Choose Currencies', desc: 'Pick your source and destination currency from 7 options.' },
    { num: '3', title: 'Send Money', desc: 'Enter recipient bank details and confirm the transfer.' }
  ];
}
