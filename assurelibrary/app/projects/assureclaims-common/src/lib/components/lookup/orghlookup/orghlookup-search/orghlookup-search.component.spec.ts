import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OrghlookupSearchComponent } from './orghlookup-search.component';

describe('OrghlookupSearchComponent', () => {
  let component: OrghlookupSearchComponent;
  let fixture: ComponentFixture<OrghlookupSearchComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OrghlookupSearchComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OrghlookupSearchComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
