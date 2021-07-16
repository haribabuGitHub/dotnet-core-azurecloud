import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ImageRightSectionComponent } from './image-right-section.component';

describe('ImageRightSectionComponent', () => {
  let component: ImageRightSectionComponent;
  let fixture: ComponentFixture<ImageRightSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ImageRightSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ImageRightSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
