import { LandingPageComponent } from './components/landing-page/landing-page.component';
//import {ThemesModule} from './themes/themes.module'
import { MenuconfigurationModule } from './../menuconfiguration/menuconfiguration.module';
import { IframerComponent } from './components/iframer/iframer.component';
import { ErrorComponent } from './components/error/error.component';
import { SearchPipe } from './pipes/search.pipe';
import { AppNumberValidateDirective } from './validators/validation';
import { ThemeService } from 'dxc-ngx-cdk';
import { AppRoutingModule } from './app-routing.module';
import { NgModule, ModuleWithProviders, SkipSelf, Optional } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatSidenavModule } from '@angular/material/sidenav';
import {
  MatToolbarModule, MatIconModule,
  MatButtonModule, MatCardModule, MatDialogModule, MatMenuModule, MatTabsModule,
  MatTooltipModule
} from '@angular/material';
//MatSlideToggleModule
import {
  GridModule, LookupModule, AssurespinnerModule,
  ConfirmationDialogModule,
  SizeDetectorModule,
  ResizeService,
  ButtonModule, AssureclaimsCommonModule
} from 'dxc-claims-lib';
import { MainComponent } from './components/main/main.component';
import { FooterComponent } from './components/footer/footer.component';
import { HeaderComponent } from './components/header/header.component';
import { SidenavComponent } from './components/sidenav/sidenav.component';
import { ResourceRequestService } from '../core/services/service-request.service';
import { RouteNavigationService } from '../services/route-navigation.service';
import { NavigationBarComponent } from './components/navigation-bar/navigation-bar.component';
import {ThemeselectModule} from './../themeselect/themeselect.module';
@NgModule({
  declarations: [HeaderComponent, FooterComponent,
    SidenavComponent, MainComponent, AppNumberValidateDirective, ErrorComponent,
    NavigationBarComponent, LandingPageComponent, IframerComponent, SearchPipe
    // MenuComponent
  ],
  imports: [
    //ThemesModule,    
    CommonModule,
    MatDialogModule,
    MatMenuModule,
    MatTabsModule,
    MatSidenavModule,
    MatToolbarModule,
    MatIconModule,
    MatTooltipModule,
    MatButtonModule,
    MatCardModule,
    //MatSlideToggleModule,
    AppRoutingModule,
    AssurespinnerModule,
    MenuconfigurationModule,
    GridModule.forRoot(), LookupModule.forRoot(),
    ConfirmationDialogModule, SizeDetectorModule,
    ButtonModule,
    ThemeselectModule
  ],
  providers: [{ provide: 'ThemeService', useClass: ThemeService }, ResizeService],
  exports: [MainComponent]
})
export class CoreModule {
  constructor(@Optional() @SkipSelf() parentModule: CoreModule) {
    if (parentModule) {
      throw new Error(
        'CoreModule is already loaded. Import it in the AppModule only');
    }
  }
  static forRoot(): ModuleWithProviders {
    return {
      ngModule: CoreModule,
      providers: [ResourceRequestService, RouteNavigationService, ResizeService]
    };
  }
}
