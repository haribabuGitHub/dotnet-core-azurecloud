import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { ConfigurationsetupService, RequiredFormat, LocalStorageService, IThemeInfo } from '@dxc-technology/halstack-angular';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AppInitializer {
  rmaConfig: any = {};
  constructor(private http: HttpClient,
    private configService: ConfigurationsetupService,
    private localStorage: LocalStorageService) {

  }
  loadConfig() {
    const val = this.localStorage.get('clientId');
    if (val === null) {
      this.localStorage.set('clientId', '0');
    }
    let myPromiseArray = [];
    myPromiseArray.push(this.http
      .get('../rmacommon/config.json')
      .toPromise());
    myPromiseArray.push(this.http
      .get('./assets/config/buttonmap.json')
      .toPromise());

    return Promise.all(myPromiseArray).then(result => {
      this.configService.config({
        SERVER: {
          RMUISERVER: result[0].RMUISERVER + '/RiskmasterUI',
          RMASERVER: result[0].RMASERVER + '/riskmasterapi',
          CLAIMSROOTURI: (result[0].CLAIMSROOTURI + (result[0].CLAIMSROOTURIVIRDIR != '' ? '/' + result[0].CLAIMSROOTURIVIRDIR : '')),
           UXRMASERVER: (window.location.protocol + '//' +
            window.location.hostname + (window.location.port ? ':' +
              window.location.port : ''))
        },
        TIMEOUT: result[0].TIMEOUT,
        AUTHENTICATIONKEY: '',
        HELPLINK: result[0].RMAHELPLINK,
        REQUIRED: RequiredFormat.STAR,
        ButtonIcon: result[1],
        ThemeInfo: new BehaviorSubject<IThemeInfo>({
          "isDarkMode": result[0].IsDarkMode,
          "isTransparent": result[0].IsTransparent,
          "themeColors": result[0].ThemeColors,
          "backgrounds": result[0].ThemeBackgrounds,
        }),
        Settings: {},
        Resources: {}
      });
    }).catch((err: any) => {
      this.configService.config({
        SERVER: {
          CLAIMSERVER: 'http://localhost/claimsapi',
          CODESERVER: 'http://localhost/claimsapi',
          RESOURCESERVER: 'http://localhost/claimsapi',
          UTITILTYSERVER: 'http://localhost/claimsapi',
          ENTITYSERVER: 'http://localhost/claimsapi',
          RMASERVER: 'http://localhost/riskmasterapi'
        },
        TIMEOUT: '90',
        AUTHENTICATIONKEY: `a1WuztmA0oJKzv3N2JNvbWUBalcZ6/pIXWSNY+Ie7evkH
            ea089/pUH3xO6P6PXFH1pq3tituSAHYT6jlLCn8ELh59OxNmT8wwLeABoUq3dx9CVPEK3YcXUWGWZFM0cWtdUo9UuhpxrJzIQkOy2nJeKzjCqBFZKcFIjgR59rSTXs=`,
        HELPLINK: '',
        REQUIRED: RequiredFormat.BORDER,
        ButtonIcon: { "save": "save", "SAVE": "save", "undo": "undo",
        "UNDO": "undo",   "create": "add",
        "CREATE": "add" },
        ThemeInfo: new BehaviorSubject<IThemeInfo>({
          "isDarkMode": false,
          "isTransparent": false,
          "themeColors": [
            {
              "color": { "primary": "#a970e8", "effect": "#e6cfff" },
              "active": false
            },
            {
              "color": { "primary": "#008ecc", "effect": "#b2dff3" },
              "active": false
            }
          ],
          "backgrounds": [
            {
              "id": "none-1",
              "active": false,
              "title": "None One",
              "background": "<svg xmlns='http://www.w3.org/2000/svg' width='100%' height='100%' viewBox='100% 100% 100% 100%'><defs><linearGradient id='svgBg' x1='0%' y1='0%' x2='0%' y2='100%'><stop offset='0%' style='stop-color:var(--glassmorphism-gradient-1);stop-opacity:1' /><stop offset='100%' style='stop-color:var(--glassmorphism-gradient-2); stop-opacity:1' /></linearGradient></defs> <rect fill='url(&quot;#svgBg&quot;)' width='100%' height='100%'/></svg>"
            },
            {
              "id": "none-2",
              "active": false,
              "title": "None Two",
              "background": "<svg xmlns='http://www.w3.org/2000/svg' width='100%' height='100%' viewBox='100% 100% 100% 100%'><defs><linearGradient id='svgBg' x1='0%' y1='0%' x2='0%' y2='100%'><stop offset='0%' style='stop-color:var(--glassmorphism-gradient-1);stop-opacity:1' /><stop offset='100%' style='stop-color:var(--glassmorphism-gradient-2); stop-opacity:1' /></linearGradient></defs> <rect fill='url(&quot;#svgBg&quot;)' width='100%' height='100%'/></svg>"
            }]
        }),
        Settings: {},
        Resources: {},
      });
    });
    // return this.http
    //   .get('../rmacommon/config.json')
    //   .toPromise()
    //   .then((data: any) => {
    //     this.configService.config({
    //       SERVER: {
    //         RMASERVER: data.RMASERVER + '/' + data.RMASERVERVIRDIR,
    //         CLAIMSROOTURI: data.RMASERVER + '/' + data.CLAIMSROOTURIVIRDIR
    //       },
    //       TIMEOUT: '90',
    //       AUTHENTICATIONKEY: '',
    //       HELPLINK: '',
    //       REQUIRED: RequiredFormat.STAR
    //     });
    //   })
    //   .catch((err: any) => {
    //     this.configService.config({
    //       SERVER: {
    //         CLAIMSERVER: 'http://localhost/claimsapi',
    //         CODESERVER: 'http://localhost/claimsapi',
    //         RESOURCESERVER: 'http://localhost/claimsapi',
    //         UTITILTYSERVER: 'http://localhost/claimsapi',
    //         ENTITYSERVER: 'http://localhost/claimsapi',
    //         RMASERVER: 'http://localhost'
    //       },
    //       TIMEOUT: '90',
    //       AUTHENTICATIONKEY: `a1WuztmA0oJKzv3N2JNvbWUBalcZ6/pIXWSNY+Ie7evkH
    //       ea089/pUH3xO6P6PXFH1pq3tituSAHYT6jlLCn8ELh59OxNmT8wwLeABoUq3dx9CVPEK3YcXUWGWZFM0cWtdUo9UuhpxrJzIQkOy2nJeKzjCqBFZKcFIjgR59rSTXs=`,
    //       HELPLINK: '',
    //       REQUIRED: RequiredFormat.BORDER
    //     });
    //   });


  }
}
