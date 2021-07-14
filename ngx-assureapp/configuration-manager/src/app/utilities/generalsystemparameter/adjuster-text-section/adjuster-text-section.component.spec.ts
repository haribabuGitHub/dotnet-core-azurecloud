import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { AdjusterTextSectionComponent } from './adjuster-text-section.component';

describe('AdjusterTextSectionComponent', () => {
  let component: AdjusterTextSectionComponent;
  let fixture: ComponentFixture<AdjusterTextSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ AdjusterTextSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(AdjusterTextSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
