import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimdesktopSectionComponent } from './claimdesktop-section.component';

describe('ClaimdesktopSectionComponent', () => {
  let component: ClaimdesktopSectionComponent;
  let fixture: ComponentFixture<ClaimdesktopSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClaimdesktopSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClaimdesktopSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
