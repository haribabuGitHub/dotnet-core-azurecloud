import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { PolicyTrackingSectionComponent } from './policy-tracking-section.component';

describe('PolicyTrackingSectionComponent', () => {
  let component: PolicyTrackingSectionComponent;
  let fixture: ComponentFixture<PolicyTrackingSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ PolicyTrackingSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(PolicyTrackingSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
