import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { IncludeinClaimidSectionComponent } from './includein-claimid-section.component';

describe('IncludeinClaimidSectionComponent', () => {
  let component: IncludeinClaimidSectionComponent;
  let fixture: ComponentFixture<IncludeinClaimidSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ IncludeinClaimidSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(IncludeinClaimidSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
