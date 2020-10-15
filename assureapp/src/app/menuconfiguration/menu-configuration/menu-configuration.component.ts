import { Router } from '@angular/router';
import { RouteNavigationService, IRoute, ClaimsModule } from './../../services/route-navigation.service';
import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { ModuleNames } from 'ag-grid-community';

@Component({
  selector: 'app-menu-configuration',
  templateUrl: './menu-configuration.component.html',
  styleUrls: ['./menu-configuration.component.scss']
})
export class MenuConfigurationComponent implements OnInit {
  moduleName = ClaimsModule;
  utMenuResources = [{
    title: 'General System Parameter',
    systemName: ClaimsModule.UTILITIES, href: '/utilities/systemparameter',
    isHovered: false
  },
  {
    title: 'Payment', systemName: ClaimsModule.UTILITIES,
    href: '/utilities/paymentparameter', isHovered: false
  },
  {
    title: 'General Claim',
    systemName: ClaimsModule.UTILITIES, href: '/utilities/lineofbusiness/241',
    isHovered: false
  },
  {
    title: 'Health Claim',
    systemName: ClaimsModule.UTILITIES, href: '/utilities/lineofbusiness/847',
    isHovered: false
  },
  {
    title: 'Life Claim',
    systemName: ClaimsModule.UTILITIES, href: '/utilities/lineofbusiness/846',
    isHovered: false
  },
  {
    title: 'Non-Occ Claim',
    systemName: ClaimsModule.UTILITIES, href: '/utilities/lineofbusiness/844',
    isHovered: false
  },
  {
    title: 'Property Claim',
    systemName: ClaimsModule.UTILITIES, href: '',
    isHovered: false
  },
  {
    title: 'Workers Compensation',
    systemName: ClaimsModule.UTILITIES, href: '/utilities/lineofbusiness/243',
    isHovered: false
  }];
  txtSearch = '';
  @Output() clickEvent = new EventEmitter<any>();
  constructor(private router: Router, private routeNavigationService: RouteNavigationService) { }

  ngOnInit() {
  }

  open = (title: string, moduleName: ClaimsModule, url: string) => {
    const route: IRoute = {
      screenId: '',
      title,
      moduleName,
      url
    };

    this.routeNavigationService.setscreenNavigate(route);
    this.clickEvent.emit(route);
  }
}
