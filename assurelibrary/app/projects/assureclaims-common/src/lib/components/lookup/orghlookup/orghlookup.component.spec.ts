import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OrghlookupComponent } from './orghlookup.component';

describe('OrghlookupComponent', () => {
  let component: OrghlookupComponent;
  let fixture: ComponentFixture<OrghlookupComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OrghlookupComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OrghlookupComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
