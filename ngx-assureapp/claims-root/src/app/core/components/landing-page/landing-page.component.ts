import { ConfigurationsetupService } from '@dxc-technology/halstack-angular';
import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-landing-page',
  templateUrl: './landing-page.component.html',
  styleUrls: ['./landing-page.component.scss']
})
export class LandingPageComponent implements OnInit {
  constructor(public config: ConfigurationsetupService) { }

  ngOnInit() {
  }

}
