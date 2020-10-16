import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { OnclaimClosedSectionComponent } from './onclaim-closed-section.component';

describe('OnclaimClosedSectionComponent', () => {
  let component: OnclaimClosedSectionComponent;
  let fixture: ComponentFixture<OnclaimClosedSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ OnclaimClosedSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(OnclaimClosedSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
