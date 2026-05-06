import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  template: `
    <footer class="bg-dark text-white text-center py-3 mt-auto">
      <small>© {{ year }} ForexApp. All rights reserved.</small>
    </footer>
  `
})
export class FooterComponent {
  year = new Date().getFullYear();
}
