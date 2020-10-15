import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewPostSectionComponent } from './view-post-section.component';

describe('ViewPostSectionComponent', () => {
  let component: ViewPostSectionComponent;
  let fixture: ComponentFixture<ViewPostSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ViewPostSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ViewPostSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
